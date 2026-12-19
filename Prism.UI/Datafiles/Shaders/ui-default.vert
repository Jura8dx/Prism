#version 330 core

layout(location = 0) in vec2 Position;
layout(location = 1) in vec4 Color;
layout(location = 2) in mediump vec2 UV0;

uniform mat4 ViewportProj;

out vec4 vertexColor;
out mediump vec2 texCoord0;

void main()
{
	vertexColor = Color;
	texCoord0 = UV0;
	gl_Position = ViewportProj * vec4(Position, 0.0, 1.0);
}