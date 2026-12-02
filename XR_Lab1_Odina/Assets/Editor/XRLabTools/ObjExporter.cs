using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace XRLabTools
{
    /// <summary>
    /// Minimal Wavefront OBJ writer (same idea as ProBuilder's Export > Obj). Used for the Week 2
    /// ProBuilder fallback: ProBuilder prop -> model file in Assets/Models -> Model importer -> Prefab.
    /// Unity is left-handed and OBJ right-handed, so X is mirrored and triangle winding reversed;
    /// Unity's OBJ importer undoes both on import.
    /// </summary>
    public static class ObjExporter
    {
        public static void Export(GameObject root, string path)
        {
            var ci = CultureInfo.InvariantCulture;
            var sb = new StringBuilder();
            sb.AppendLine("# Exported by XRLabTools.ObjExporter (ProBuilder fallback, units: meters)");
            int offset = 1;
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>())
            {
                var mesh = mf.sharedMesh;
                if (mesh == null) continue;
                var toRoot = root.transform.worldToLocalMatrix * mf.transform.localToWorldMatrix;
                sb.AppendLine("o " + mf.gameObject.name);
                var v = mesh.vertices; var n = mesh.normals; var uv = mesh.uv;
                foreach (var p in v)
                {
                    var w = toRoot.MultiplyPoint3x4(p);
                    sb.AppendLine(string.Format(ci, "v {0} {1} {2}", -w.x, w.y, w.z));
                }
                for (int i = 0; i < v.Length; i++)
                {
                    var t = i < uv.Length ? uv[i] : Vector2.zero;
                    sb.AppendLine(string.Format(ci, "vt {0} {1}", t.x, t.y));
                }
                for (int i = 0; i < v.Length; i++)
                {
                    var w = i < n.Length ? toRoot.MultiplyVector(n[i]).normalized : Vector3.up;
                    sb.AppendLine(string.Format(ci, "vn {0} {1} {2}", -w.x, w.y, w.z));
                }
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    var tris = mesh.GetTriangles(s);
                    for (int i = 0; i < tris.Length; i += 3)
                    {
                        int a = tris[i] + offset, b = tris[i + 1] + offset, c = tris[i + 2] + offset;
                        sb.AppendLine($"f {c}/{c}/{c} {b}/{b}/{b} {a}/{a}/{a}");
                    }
                }
                offset += v.Length;
            }
            File.WriteAllText(path, sb.ToString());
        }
    }
}
