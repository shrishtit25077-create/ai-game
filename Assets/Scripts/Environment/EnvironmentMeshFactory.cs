using System.Collections.Generic;
using UnityEngine;
using ParadoxMarket.Player;

namespace ParadoxMarket.Environment
{
    /// <summary>
    /// Reusable procedural mesh, material, and character rig builder for realistic atmospheric scenes.
    /// </summary>
    public static class EnvironmentMeshFactory
    {
        public static Material CreateLitMaterial(Color color, float metallic = 0.05f, float smoothness = 0.25f, Color? emission = null)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Unlit/Color");

            var mat = new Material(shader);
            mat.color = color;
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
            if (emission.HasValue && mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value);
            }
            return mat;
        }

        public static GameObject CreateBox(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, bool collider = true, Quaternion? rot = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot ?? Quaternion.identity;
            go.transform.localScale = scale;
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!collider)
            {
                var col = go.GetComponent<Collider>();
                if (col != null) Object.Destroy(col);
            }
            return go;
        }

        public static GameObject CreateCylinder(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, bool collider = false, Quaternion? rot = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot ?? Quaternion.identity;
            go.transform.localScale = scale;
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!collider)
            {
                var col = go.GetComponent<Collider>();
                if (col != null) Object.Destroy(col);
            }
            return go;
        }

        public static GameObject CreateSphere(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, bool collider = false)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!collider)
            {
                var col = go.GetComponent<Collider>();
                if (col != null) Object.Destroy(col);
            }
            return go;
        }

        /// <summary>
        /// Generates a procedural 3D torus ring mesh for gravitational anomalies, portals, and the Formless One.
        /// </summary>
        public static GameObject CreateTorusRing(string name, Transform parent, Vector3 pos, float majorRadius, float minorRadius, Material mat, Quaternion? rot = null)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot ?? Quaternion.identity;

            var mf = go.AddComponent<MeshFilter>();
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mf.sharedMesh = BuildTorusMesh(majorRadius, minorRadius, 48, 14);
            return go;
        }

        private static Mesh BuildTorusMesh(float majorR, float minorR, int segU, int segV)
        {
            Mesh mesh = new Mesh { name = "ProceduralTorus" };
            int vCount = (segU + 1) * (segV + 1);
            var verts = new Vector3[vCount];
            var norms = new Vector3[vCount];
            var uvs = new Vector2[vCount];
            var tris = new List<int>(segU * segV * 6);

            int idx = 0;
            for (int u = 0; u <= segU; u++)
            {
                float theta = (float)u / segU * Mathf.PI * 2f;
                Vector3 center = new Vector3(Mathf.Cos(theta) * majorR, 0f, Mathf.Sin(theta) * majorR);

                for (int v = 0; v <= segV; v++)
                {
                    float phi = (float)v / segV * Mathf.PI * 2f;
                    Vector3 radial = new Vector3(Mathf.Cos(theta) * Mathf.Cos(phi), Mathf.Sin(phi), Mathf.Sin(theta) * Mathf.Cos(phi));
                    verts[idx] = center + radial * minorR;
                    norms[idx] = radial.normalized;
                    uvs[idx] = new Vector2((float)u / segU, (float)v / segV);
                    idx++;
                }
            }

            for (int u = 0; u < segU; u++)
            {
                for (int v = 0; v < segV; v++)
                {
                    int a = u * (segV + 1) + v;
                    int b = (u + 1) * (segV + 1) + v;
                    int c = (u + 1) * (segV + 1) + (v + 1);
                    int d = u * (segV + 1) + (v + 1);
                    tris.Add(a); tris.Add(d); tris.Add(b);
                    tris.Add(b); tris.Add(d); tris.Add(c);
                }
            }

            mesh.vertices = verts;
            mesh.normals = norms;
            mesh.uv = uvs;
            mesh.triangles = tris.ToArray();
            return mesh;
        }

        /// <summary>
        /// Spawns a realistically proportioned playable protagonist (Dr. Aris Vance) with CharacterController.
        /// </summary>
        public static GameObject SpawnProtagonist(Vector3 position, float yawDegrees)
        {
            var root = new GameObject("Player_Aris");
            root.tag = "Player";
            root.transform.position = position;
            root.transform.rotation = Quaternion.Euler(0f, yawDegrees, 0f);

            var cc = root.AddComponent<CharacterController>();
            cc.height = 1.78f;
            cc.radius = 0.34f;
            cc.center = new Vector3(0f, 0.90f, 0f);

            var visual = new GameObject("VisualRig");
            visual.transform.SetParent(root.transform, false);

            Material jacketMat = CreateLitMaterial(new Color(0.24f, 0.21f, 0.17f), 0.1f, 0.25f);
            Material pantsMat = CreateLitMaterial(new Color(0.15f, 0.16f, 0.18f), 0.05f, 0.2f);
            Material skinMat = CreateLitMaterial(new Color(0.76f, 0.59f, 0.48f), 0f, 0.35f);
            Material hairMat = CreateLitMaterial(new Color(0.22f, 0.20f, 0.19f), 0f, 0.2f);

            // Torso & Head
            CreateBox("Torso", visual.transform, new Vector3(0f, 1.15f, 0f), new Vector3(0.42f, 0.54f, 0.24f), jacketMat, false);
            CreateSphere("Head", visual.transform, new Vector3(0f, 1.62f, 0f), new Vector3(0.22f, 0.25f, 0.23f), skinMat, false);
            CreateSphere("Hair", visual.transform, new Vector3(0f, 1.67f, -0.02f), new Vector3(0.23f, 0.19f, 0.24f), hairMat, false);

            // Limbs pivoted at joints
            Transform lLeg = CreateLimbPivot("LeftLeg", visual.transform, new Vector3(-0.11f, 0.88f, 0f), new Vector3(0.14f, 0.84f, 0.15f), pantsMat);
            Transform rLeg = CreateLimbPivot("RightLeg", visual.transform, new Vector3(0.11f, 0.88f, 0f), new Vector3(0.14f, 0.84f, 0.15f), pantsMat);
            Transform lArm = CreateLimbPivot("LeftArm", visual.transform, new Vector3(-0.28f, 1.38f, 0f), new Vector3(0.12f, 0.62f, 0.12f), jacketMat);
            Transform rArm = CreateLimbPivot("RightArm", visual.transform, new Vector3(0.28f, 1.38f, 0f), new Vector3(0.12f, 0.62f, 0.12f), jacketMat);

            var ctrl = root.AddComponent<PlayerController>();
            ctrl.BindLimbs(visual.transform, lLeg, rLeg, lArm, rArm);
            return root;
        }

        /// <summary>
        /// Spawns a proportioned humanoid NPC (child or adult).
        /// </summary>
        public static GameObject SpawnHumanoidNPC(string npcName, Vector3 pos, float yaw, float heightScale, Color outfitColor, Color hairColor)
        {
            var root = new GameObject(npcName);
            root.tag = "NPC";
            root.transform.position = pos;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            root.transform.localScale = Vector3.one * heightScale;

            var col = root.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 0.9f, 0f);
            col.height = 1.75f;
            col.radius = 0.35f;

            Material outfit = CreateLitMaterial(outfitColor, 0.05f, 0.22f);
            Material pants = CreateLitMaterial(new Color(0.18f, 0.19f, 0.22f), 0.05f, 0.2f);
            Material skin = CreateLitMaterial(new Color(0.79f, 0.63f, 0.52f), 0f, 0.3f);
            Material hair = CreateLitMaterial(hairColor, 0f, 0.2f);

            CreateBox("Torso", root.transform, new Vector3(0f, 1.12f, 0f), new Vector3(0.38f, 0.50f, 0.22f), outfit, false);
            CreateSphere("Head", root.transform, new Vector3(0f, 1.56f, 0f), new Vector3(0.21f, 0.23f, 0.22f), skin, false);
            CreateSphere("Hair", root.transform, new Vector3(0f, 1.61f, -0.02f), new Vector3(0.23f, 0.21f, 0.24f), hair, false);
            CreateLimbPivot("LeftLeg", root.transform, new Vector3(-0.10f, 0.85f, 0f), new Vector3(0.13f, 0.82f, 0.14f), pants);
            CreateLimbPivot("RightLeg", root.transform, new Vector3(0.10f, 0.85f, 0f), new Vector3(0.13f, 0.82f, 0.14f), pants);
            CreateLimbPivot("LeftArm", root.transform, new Vector3(-0.25f, 1.33f, 0f), new Vector3(0.11f, 0.56f, 0.11f), outfit);
            CreateLimbPivot("RightArm", root.transform, new Vector3(0.25f, 1.33f, 0f), new Vector3(0.11f, 0.56f, 0.11f), outfit);

            return root;
        }

        private static Transform CreateLimbPivot(string name, Transform parent, Vector3 pivotLocalPos, Vector3 size, Material mat)
        {
            var pivot = new GameObject(name);
            pivot.transform.SetParent(parent, false);
            pivot.transform.localPosition = pivotLocalPos;

            var limb = GameObject.CreatePrimitive(PrimitiveType.Cube);
            limb.name = "Mesh";
            limb.transform.SetParent(pivot.transform, false);
            limb.transform.localPosition = new Vector3(0f, -size.y * 0.5f, 0f);
            limb.transform.localScale = size;
            limb.GetComponent<Renderer>().sharedMaterial = mat;
            var c = limb.GetComponent<Collider>();
            if (c != null) Object.Destroy(c);
            return pivot.transform;
        }
    }
}
