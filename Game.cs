using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System.Drawing;

namespace GAMAssignment3
{
    public class Game : GameWindow
    {
        private int vao, vbo, ebo, shaderProgram;
        private float xAngle = 0.0f;
        private float yAngle = 0.0f;
        private Matrix4 projection;

        public Game()
            : base(GameWindowSettings.Default, NativeWindowSettings.Default)
        {
            // Set window size to 1280x768
            this.Size = new Vector2i(1280, 768);
            // Center the window on the screen
            this.CenterWindow(this.Size);
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            // Update the OpenGL viewport to match the new window dimensions
            GL.Viewport(0, 0, e.Width, e.Height);
            base.OnResize(e);
        }

        protected override void OnLoad()
        {
            base.OnLoad();
            // Set the clear color to a dark gray
            GL.ClearColor(Color.DarkGray);
            // Enable depth testing to properly render 3D shapes
            GL.Enable(EnableCap.DepthTest);

            // Define vertices for a cube
            float[] vertices = {
                // Front face vertices
                -0.5f,  0.5f,  0.5f,  // 0: Front Top-left
                 0.5f,  0.5f,  0.5f,  // 1: Front Top-right
                 0.5f, -0.5f,  0.5f,  // 2: Front Bottom-right
                -0.5f, -0.5f,  0.5f,  // 3: Front Bottom-left
                
                // Back face vertices
                -0.5f,  0.5f, -0.5f,  // 4: Back Top-left
                 0.5f,  0.5f, -0.5f,  // 5: Back Top-right
                 0.5f, -0.5f, -0.5f,  // 6: Back Bottom-right
                -0.5f, -0.5f, -0.5f,  // 7: Back Bottom-left
            };

            uint[] indices = {
                // Front face
                0, 1, 2,
                2, 3, 0,
                
                // Right face
                1, 5, 6,
                6, 2, 1,
                
                // Back face
                5, 4, 7,
                7, 6, 5,
                
                // Left face
                4, 0, 3,
                3, 7, 4,
                
                // Top face
                3, 2, 6,
                6, 7, 3,
                
                // Bottom face
                4, 5, 1,
                1, 0, 4
            };

            // Generate and bind VAO and VBO
            vao = GL.GenVertexArray();
            vbo = GL.GenBuffer();
            ebo = GL.GenBuffer();

            GL.BindVertexArray(vao);

            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);

            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ebo);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.StaticDraw);

            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.BindVertexArray(0);

            // Create perspective projection matrix
            float aspectRatio = Size.X / (float)Size.Y;
            projection = Matrix4.CreatePerspectiveFieldOfView(
                MathHelper.DegreesToRadians(45.0f),
                aspectRatio,
                0.1f, 100.0f);

            // Compile shaders and link them into a shader program
            string vertexShaderSource = @"
                #version 330 core
                layout(location = 0) in vec3 aPosition;
                
                uniform mat4 model;
                uniform mat4 view;
                uniform mat4 projection;
                
                void main()
                {
                    gl_Position = projection * view * model * vec4(aPosition, 1.0);
                }";
            string fragmentShaderSource = @"
                #version 330 core
                out vec4 FragColor;
                void main()
                {
                    FragColor = vec4(1.0, 0.5, 0.2, 1.0);
                }";

            // Compile shaders
            int vertexShaderHandle = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(vertexShaderHandle, vertexShaderSource);
            GL.CompileShader(vertexShaderHandle);
            CheckShaderCompile(vertexShaderHandle, "Vertex Shader");

            int fragmentShaderHandle = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(fragmentShaderHandle, fragmentShaderSource);
            GL.CompileShader(fragmentShaderHandle);
            CheckShaderCompile(fragmentShaderHandle, "Fragment Shader");

            // Create shader program and link shaders
            shaderProgram = GL.CreateProgram();
            GL.AttachShader(shaderProgram, vertexShaderHandle);
            GL.AttachShader(shaderProgram, fragmentShaderHandle);
            GL.LinkProgram(shaderProgram);

            // Cleanup shaders after linking (no longer needed individually)
            GL.DetachShader(shaderProgram, vertexShaderHandle);
            GL.DetachShader(shaderProgram, fragmentShaderHandle);
            GL.DeleteShader(vertexShaderHandle);
            GL.DeleteShader(fragmentShaderHandle);
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);
            var k = KeyboardState;
            if (k.IsKeyDown(Keys.Right)) 
            { 
                if (xAngle > 360.0f) xAngle -= 360.0f;
                xAngle += 1.0f;
            }
            if (k.IsKeyDown(Keys.Left))
            {
                if (xAngle < 0.0f) xAngle = 360.0f;
                xAngle -= 1.0f;
            }
            if (k.IsKeyDown(Keys.Down))
            {
                if (yAngle > 360.0f) yAngle -= 360.0f;
                yAngle += 1.0f;
            }
            if (k.IsKeyDown(Keys.Up))
            {
                if (yAngle < 0.0f) yAngle = 360.0f;
                yAngle -= 1.0f;
            }
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);
            // Clear the screen with background color
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            // Use our shader program
            GL.UseProgram(shaderProgram);

            // Create transformation matrices
            Matrix4 model = Matrix4.CreateRotationY(MathHelper.DegreesToRadians(xAngle)) *
                           Matrix4.CreateRotationX(MathHelper.DegreesToRadians(yAngle));
            // Move the camera back by 3 units
            Matrix4 view = Matrix4.CreateTranslation(0.0f, 0.0f, -3.0f);
            // Set uniform values
            int modelLoc = GL.GetUniformLocation(shaderProgram, "model");
            int viewLoc = GL.GetUniformLocation(shaderProgram, "view");
            int projLoc = GL.GetUniformLocation(shaderProgram, "projection");

            GL.UniformMatrix4(modelLoc, false, ref model);
            GL.UniformMatrix4(viewLoc, false, ref view);
            GL.UniformMatrix4(projLoc, false, ref projection);

            // Bind the VAO and draw the cube
            GL.BindVertexArray(vao);
            // 36 indices for the cube (6 faces * 2 triangles * 3 vertices)
            GL.DrawElements(PrimitiveType.Triangles, 36, DrawElementsType.UnsignedInt, 0);
            GL.BindVertexArray(0);
            // Display the rendered frame
            SwapBuffers();
        }

        protected override void OnUnload()
        {
            // Unbind and delete vbo and ebo
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
            GL.DeleteBuffer(vbo);
            GL.DeleteBuffer(ebo);
            // Unbind and delete vao
            GL.BindVertexArray(0);
            GL.DeleteVertexArray(vao);
            // Delete shader program
            GL.UseProgram(0);
            GL.DeleteProgram(shaderProgram);
            base.OnUnload();
        }


        private void CheckShaderCompile(int shaderHandle, string shaderName)
        {
            GL.GetShader(shaderHandle, ShaderParameter.CompileStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetShaderInfoLog(shaderHandle);
                Console.WriteLine($"Error compiling {shaderName}: {infoLog}");
            }
        }
    }
}
