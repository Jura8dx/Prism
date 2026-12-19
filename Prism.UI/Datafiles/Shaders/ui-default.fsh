#version 330 core

uniform sampler2D texture0;

in vec4 vertexColor;
in mediump vec2 texCoord0;

out vec4 FragColor;

void main()
{
	FragColor = texture(texture0, texCoord0) * vertexColor;
}
