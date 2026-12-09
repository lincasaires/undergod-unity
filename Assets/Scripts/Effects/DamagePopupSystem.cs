using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

public class DamagePopupSystem : MonoBehaviour
{
    public static DamagePopupSystem Instance;

    struct Popup
    {
        public Vector3 pos;
        public Vector3 vel;
        public float life;
        public int value;
    }

    const int MAX_BATCH = 1023;
    const float LIFE = 1.1f;
    const float GRAVITY = -20f;

    List<Popup> popups = new List<Popup>(2048);

    Matrix4x4[] matrices = new Matrix4x4[MAX_BATCH];
    Vector4[] digitUV = new Vector4[MAX_BATCH];
    float[] alpha = new float[MAX_BATCH];

    MaterialPropertyBlock block;

    public Mesh quad;
    public Material material;

    public float size = 0.5f;
    public float spacing = 0.35f;

    Camera cam;
    CommandBuffer cmd;

    void Awake()
    {
        Instance = this;

        cam = Camera.main;

        block = new MaterialPropertyBlock();

        cmd = new CommandBuffer();
        cmd.name = "DamagePopups";

        cam.AddCommandBuffer(CameraEvent.AfterEverything, cmd);

        if (quad == null)
            quad = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
    }

    public void Register(Vector3 pos, int damage)
    {
        Popup p;

        p.pos = pos + Vector3.up * 0.7f;

        p.vel = new Vector3(
            Random.Range(-1.2f, 1.2f),
            Random.Range(5f, 7f),
            0
        );

        p.life = LIFE;
        p.value = damage;

        popups.Add(p);
    }

    void LateUpdate()
    {
        cmd.Clear();

        float dt = Time.deltaTime;

        int batchCount = 0;

        Quaternion camRot = cam.transform.rotation;

        for (int i = popups.Count - 1; i >= 0; i--)
        {
            Popup p = popups[i];

            p.life -= dt;

            if (p.life <= 0)
            {
                popups.RemoveAt(i);
                continue;
            }

            p.vel.y += GRAVITY * dt;
            p.pos += p.vel * dt;

            float t = p.life / LIFE;

            float scale = size * (0.8f + Mathf.Sin(t * Mathf.PI) * 0.4f);

            int value = p.value;

            int digits = 1;
            int tmp = value;

            while (tmp >= 10)
            {
                tmp /= 10;
                digits++;
            }

            float startOffset = -(digits - 1) * spacing * 0.5f;

            for (int d = 0; d < digits; d++)
            {
                int digit = value % 10;
                value /= 10;

                Vector3 pos =
                    p.pos +
                    new Vector3(startOffset + (digits - d - 1) * spacing, 0, 0);

                matrices[batchCount] = Matrix4x4.TRS(
                    pos,
                    camRot,
                    Vector3.one * scale
                );

                float uvWidth = 0.1f;

                digitUV[batchCount] = new Vector4(
                    digit * uvWidth,
                    0,
                    uvWidth,
                    1
                );

                alpha[batchCount] = Mathf.SmoothStep(0, 1, t);

                batchCount++;

                if (batchCount == MAX_BATCH)
                {
                    DrawBatch(batchCount);
                    batchCount = 0;
                }
            }

            popups[i] = p;
        }

        if (batchCount > 0)
            DrawBatch(batchCount);
    }

    void DrawBatch(int count)
    {
        block.SetVectorArray("_DigitUV", digitUV);
        block.SetFloatArray("_Alpha", alpha);

        cmd.DrawMeshInstanced(
            quad,
            0,
            material,
            0,
            matrices,
            count,
            block
        );
    }
}