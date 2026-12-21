using System;
using System.IO;
using System.Collections.Generic;
using OpenTK.Graphics.OpenGL4;

namespace Prism.UI.Graphics
{
    public class Shader : IDisposable
    {
        internal int ProgramHandle { get; }

        internal int VertexHandle { get; }

        internal int FragmentHandle { get; }

        internal readonly Dictionary<string, int> uniforms = [];

        public int this[string id] => uniforms.TryGetValue(id, out int v) ? v : -1;
        
        bool disposedValue = false;

        internal Shader(string vertex, string fragment)
        {
            VertexHandle = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(VertexHandle, vertex);

            FragmentHandle = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(FragmentHandle, fragment);

            Compile(VertexHandle);
            Compile(FragmentHandle);

            ProgramHandle = GL.CreateProgram();

            GL.AttachShader(ProgramHandle, VertexHandle);
            GL.AttachShader(ProgramHandle, FragmentHandle);
            GL.LinkProgram(ProgramHandle);

            GL.GetProgram(ProgramHandle, GetProgramParameterName.LinkStatus, out int success);
            if(success == 0)
                Console.WriteLine(GL.GetProgramInfoLog(ProgramHandle));

            GL.DetachShader(ProgramHandle, VertexHandle);
            GL.DetachShader(ProgramHandle, FragmentHandle);
            GL.DeleteShader(VertexHandle);
            GL.DeleteShader(FragmentHandle);

            GL.GetProgram(ProgramHandle, GetProgramParameterName.ActiveUniforms, out int numUniforms);

            for(int i = 0; i < numUniforms; i++)
            {
                string name = GL.GetActiveUniform(ProgramHandle, i, out _, out _);
                int location = GL.GetUniformLocation(ProgramHandle, name);
                uniforms.Add(name, location);
            }
        }

        internal void Use() => GL.UseProgram(ProgramHandle);

        public static Shader Load(string dir, string name)
        {
            string vertexPath = Path.Combine(dir, $"{name}.vsh");
            string fragmentPath = Path.Combine(dir, $"{name}.fsh");

            string vertexCode = File.ReadAllText(vertexPath);
            string fragmentCode = File.ReadAllText(fragmentPath);

            return new Shader(vertexCode, fragmentCode);
        }

        private static bool Compile(int handle)
        {
            GL.CompileShader(handle);
            GL.GetShader(handle, ShaderParameter.CompileStatus, out int success);

            if(success == 0)
            {
                Console.WriteLine(GL.GetShaderInfoLog(handle));
                return false;
            }

            return true;
        }

        private void Dispose(bool disposing)
        {
            if (!disposedValue && disposing)
            {
                GL.DeleteProgram(ProgramHandle);
                disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        ~Shader()
        {
            if (!disposedValue)
            {
                Console.WriteLine($"({nameof(Shader)}) Memory leak detected! Did you forget to call Dispose()?");
            }
        }
    }
}
