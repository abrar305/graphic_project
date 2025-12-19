using System;
using System.IO;
using System.Diagnostics;
using Tao.OpenGl;
using GlmNet;

namespace Graphics
{
    class Renderer
    {
        Shader shader;

        mat4 ViewMatrix;
        mat4 ModelMatrix;
        mat4 ProjectionMatrix;

        uint VertexBufferID;
        uint IndexBufferID;

        int ShaderModelMatrixID;
        int ShaderViewMatrixID;
        int ShaderProjectionMatrixID;

        Stopwatch timer = Stopwatch.StartNew();

        float Angle = 0;
        float rotationAngle = 0;
        public float rotationSpeed = 0;

        public float translationX = 0;
        public float translationY = 0;
        public float translationZ = 0;

        public void Initialize()
        {
            string projectPath = Directory.GetParent(Environment.CurrentDirectory).Parent.FullName;

            shader = new Shader(
                projectPath + "\\Shaders\\SimpleVertexShader.vertexshader",
                projectPath + "\\Shaders\\SimpleFragmentShader.fragmentshader"
            );

            Gl.glClearColor(0.86f, 0.93f, 1.0f, 1);

            float[] vertices =
            {
                // x, y, z,     r, g, b
                -1.028f,  0.661f, 0,  0,0,0, // A 0
                -0.849f,  0.917f, 0,  0,0,0, // C 1
                -0.468f,  1.006f, 0,  0,0,0, // D 2
                -0.158f,  0.863f, 0,  0,0,0, // E 3
                -0.010f,  0.652f, 0,  0,0,0, // F 4
                 0.000f,  0.400f, 0,  0,0,0, // G 5
                -0.737f,  0.127f, 0,  .75f,.77f,.85f, // H 6
                -0.898f,  0.078f, 0,  .75f,.77f,.85f, // I 7
                 -0.705f, -0.164f, 0,  .75f,.77f,.85f, // J 8
                -0.028f, -0.406f, 0,  .75f,.77f,.85f, // K 9
                -0.418f, -0.510f, 0,  .75f,.77f,.85f, // L 10
                -0.006f, -0.868f, 0,  .75f,.77f,.85f, // M 11
                 0.376f, -0.514f, 0,  .75f,.77f,.85f, // N 12
                 0.685f, -0.178f, 0,  .75f,.77f,.85f, // O 13
                 0.851f,  0.047f, 0,  .75f,.77f,.85f, // P 14
                 0.730f,  0.109f, 0,  .75f,.77f,.85f, // Q 15
                 0.999f,  0.625f, 0,  .75f,.77f,.85f, // R 16
                 0.824f,  0.885f, 0,  .75f,.77f,.85f, // S 17
                 0.447f,  0.980f, 0,  .75f,.77f,.85f, // T 18
                 0.151f,  0.854f, 0,  .75f,.77f,.85f  // U 19
            };

            VertexBufferID = GPU.GenerateBuffer(vertices);

            ushort[] indices =
            {
                0,1,2,      // acd
                0,2,6,      // adh
                0,6,7,      // ahi
                6,2,5,      // hdg
                2,5,4,3,    // dgfe
                4,5,18,19,  // fgtu
                18,5,15,    // tgq
                18,15,16,   // tqr
                18,16,17,   // trs
                16,14,15,   // rpq
                14,15,13,   // pqo
                5,15,9,     // gqk
                9,15,13,12, // kqon
                9,12,11,    // knm
                9,11,10,    // kml
                9,10,8,6,   // kljh
                6,7,8,      // hij
                5,6,9       // ghk
            };

            IndexBufferID = GPU.GenerateElementBuffer(indices);

            ViewMatrix = glm.lookAt(
                new vec3(0, 0, 5),
                new vec3(0, 0, 0),
                new vec3(0, 1, 0)
            );

            ModelMatrix = glm.translate(new mat4(1), new vec3(0, -0.3f, 0));

            ProjectionMatrix = glm.perspective(45f, 4f / 3f, 0.1f, 100f);

            shader.UseShader();

            ShaderModelMatrixID = Gl.glGetUniformLocation(shader.ProgramID, "modelMatrix");
            ShaderViewMatrixID = Gl.glGetUniformLocation(shader.ProgramID, "viewMatrix");
            ShaderProjectionMatrixID = Gl.glGetUniformLocation(shader.ProgramID, "projectionMatrix");

            Gl.glUniformMatrix4fv(ShaderViewMatrixID, 1, Gl.GL_FALSE, ViewMatrix.to_array());
            Gl.glUniformMatrix4fv(ShaderProjectionMatrixID, 1, Gl.GL_FALSE, ProjectionMatrix.to_array());
        }

        public void Draw()
        {
            shader.UseShader();
            Gl.glClear(Gl.GL_COLOR_BUFFER_BIT);

            Gl.glBindBuffer(Gl.GL_ARRAY_BUFFER, VertexBufferID);
            Gl.glBindBuffer(Gl.GL_ELEMENT_ARRAY_BUFFER, IndexBufferID);

            Gl.glUniformMatrix4fv(ShaderModelMatrixID, 1, Gl.GL_FALSE, ModelMatrix.to_array());

            Gl.glEnableVertexAttribArray(0);
            Gl.glEnableVertexAttribArray(1);

            Gl.glVertexAttribPointer(0, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), IntPtr.Zero);
            Gl.glVertexAttribPointer(1, 3, Gl.GL_FLOAT, Gl.GL_FALSE, 6 * sizeof(float), (IntPtr)(3 * sizeof(float)));

            //DRAW 
            int offset = 0;
            int[] sizes = { 3, 3, 3, 3, 4, 4, 3, 3, 3, 3, 3, 3, 4, 3, 3, 4, 3, 3 };

            for (int i = 0; i < sizes.Length; i++)
            {
                if (sizes[i] == 3)
                    Gl.glDrawElements(Gl.GL_TRIANGLES, 3, Gl.GL_UNSIGNED_SHORT, (IntPtr)(offset * sizeof(ushort)));
                else
                    Gl.glDrawElements(Gl.GL_POLYGON, sizes[i], Gl.GL_UNSIGNED_SHORT, (IntPtr)(offset * sizeof(ushort)));

                offset += sizes[i];
            }

            Gl.glDisableVertexAttribArray(0);
            Gl.glDisableVertexAttribArray(1);
        }


        public void Update()
        {
            timer.Stop();
            float dt = timer.ElapsedMilliseconds / 1000f;

            rotationAngle += dt * rotationSpeed;

            ModelMatrix = new mat4(1); 
            ModelMatrix = glm.translate(ModelMatrix, new vec3(translationX, translationY, translationZ));
            ModelMatrix = glm.rotate(ModelMatrix, rotationAngle, new vec3(0, 0, 1));

            timer.Reset();
            timer.Start();
        }





        public void CleanUp()
        {
            shader.DestroyShader();
        }
    }
}
