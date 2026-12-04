using System;
using System.Collections.Generic;
using System.IO;
using Obi;
using UnityEditor;
using UnityEngine;

// Editor-only helper for the WithoutVR branch's StaticStretch benchmark.
// Generates tethers on a COPY of the cloth blueprint; does not pin particles.
// ObiStaticStretch pins the corresponding support nodes at simulation startup.
public static class ObiTetherGenerator
{
    [DrawGizmo(GizmoType.Selected)]
    static void DrawTethers(ObiCloth cloth, GizmoType type)
    {
        var bp = cloth.clothBlueprint;

        if (bp == null || bp.tetherConstraintsData == null)
            return;

        Gizmos.color = Color.yellow;

        foreach (var batch in bp.tetherConstraintsData.batches)
        {
            for (int i = 0; i < batch.activeConstraintCount; i++)
            {
                int a = batch.particleIndices[2 * i];
                int b = batch.particleIndices[2 * i + 1];

                Gizmos.DrawLine(GetPosition(a), GetPosition(b));
            }
        }

        Vector3 GetPosition(int i)
        {
            if (Application.isPlaying && cloth.isLoaded)
                return cloth.solver.transform.TransformPoint(
                    (Vector3)cloth.solver.positions[cloth.solverIndices[i]]);

            return cloth.transform.TransformPoint(bp.positions[i]);
        }
    }

    [MenuItem("Tools/Obi/Generate Static Stretch Tethers")]
    public static void Generate()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("Exit Play Mode before generating tethers.");
            return;
        }

        var go = Selection.activeGameObject;
        var benchmark = go != null ? go.GetComponent<ObiStaticStretch>() : null;
        if (benchmark == null || benchmark.cloth == null)
        {
            Debug.LogError("Select the GameObject with ObiStaticStretch in the StaticStretch scene.");
            return;
        }

        var cloth = benchmark.cloth;
        var original = cloth.clothBlueprint;
        // StaticStretch currently requires a complete 21 x 21 grid.
        if (original == null || original.positions == null ||
            original.positions.Length != 441 || original.activeParticleCount != 441)
        {
            Debug.LogError("Assign the generated 21 x 21 cloth blueprint used by StaticStretch.");
            return;
        }

        // The benchmark orders its grid by WORLD height, so this also
        // works for either +90 or -90 degree rotation about the actor X axis.
        float topY = float.NegativeInfinity;
        float bottomY = float.PositiveInfinity;
        var worldY = new float[original.positions.Length];
        for (int i = 0; i < worldY.Length; ++i)
        {
            worldY[i] = cloth.transform.TransformPoint(original.positions[i]).y;
            topY = Mathf.Max(topY, worldY[i]);
            bottomY = Mathf.Min(bottomY, worldY[i]);
        }

        const float tolerance = 0.0001f;
        var top = new List<int>();
        for (int i = 0; i < worldY.Length; ++i)
            if (Mathf.Abs(worldY[i] - topY) <= tolerance)
                top.Add(i);

        if (top.Count != 21 || Mathf.Abs(topY - bottomY - 0.7f) > tolerance)
        {
            Debug.LogError("Expected a vertical 0.7 m cloth with 21 particles along its top edge. Check the actor rotation/scale.");
            return;
        }

        // These are BLUEPRINT particle IDs, not solver or material-grid IDs.
        // Sorting by local X selects the same two corners as StrainCore.
        top.Sort((a, b) => original.positions[a].x.CompareTo(original.positions[b].x));
        if (benchmark.supportMode == StrainCore.SupportMode.TwoTopCorners)
            top = new List<int> { top[0], top[top.Count - 1] };

        bool[] selected = new bool[original.positions.Length];
        foreach (int i in top)
            selected[i] = true;

        string originalPath = AssetDatabase.GetAssetPath(original);
        if (string.IsNullOrEmpty(originalPath) || !originalPath.EndsWith(".asset", StringComparison.OrdinalIgnoreCase))
        {
            Debug.LogError("The cloth blueprint must be a saved .asset file.");
            return;
        }

        string suffix = benchmark.supportMode == StrainCore.SupportMode.TwoTopCorners
            ? "_Tethers_TwoTopCorners" : "_Tethers_FullTopEdge";
        string folder = Path.GetDirectoryName(originalPath).Replace('\\', '/');
        string path = AssetDatabase.GenerateUniqueAssetPath(folder + "/" +
            Path.GetFileNameWithoutExtension(originalPath) + suffix + ".asset");

        if (!AssetDatabase.CopyAsset(originalPath, path))
        {
            Debug.LogError("Could not copy the cloth blueprint.");
            return;
        }

        try
        {
            var copy = AssetDatabase.LoadAssetAtPath<ObiClothBlueprint>(path);
            if (copy == null)
                throw new InvalidOperationException("Could not load the copied blueprint.");

            // Obi's native generator replaces existing tether data on the copy.
            copy.GenerateTethers(selected);

            int count = 0;
            var data = copy.tetherConstraintsData;
            if (data != null)
                foreach (var batch in data.batches)
                    for (int i = 0; i < batch.activeConstraintCount; ++i)
                    {
                        int free = batch.particleIndices[2 * i];
                        int anchor = batch.particleIndices[2 * i + 1];
                        if (selected[free] || !selected[anchor])
                            throw new InvalidOperationException("Generated tether has an incorrect anchor or free particle.");
                        count++;
                    }
            // One tether per free particle to the connected upper edge;
            // two per free particle when the fixed corners are separate islands.
            int expected = top.Count == 21 ? 420 : 878;
            if (count != expected)
                throw new InvalidOperationException($"Expected {expected} tethers, got {count}. Check blueprint connectivity.");

            EditorUtility.SetDirty(copy);
            AssetDatabase.SaveAssets();
            Selection.activeObject = copy;
            EditorGUIUtility.PingObject(copy);
            Debug.Log($"Generated {count} tethers using {top.Count} anchors ({benchmark.supportMode}). " +
                      $"Assign this blueprint to the StaticStretch Obi Cloth: {path}\n" +
                      "Anchor blueprint indices: " + string.Join(", ", top));
        }
        catch (Exception e)
        {
            // Do not leave an invalid experimental asset behind.
            AssetDatabase.DeleteAsset(path);
            Debug.LogError("StaticStretch tether generation failed: " + e.Message);
        }
    }
}
