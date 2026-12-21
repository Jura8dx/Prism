#version 330 core

uniform sampler2D texture0;

in vec4 vertexColor;
in mediump vec2 texCoord0;

out vec4 FragColor;

void main()
{
    float alpha = texture(texture0, texCoord0).r;
	FragColor = vec4(vertexColor.rgb, alpha);
    // FragColor = vec4(alpha, alpha, alpha, 1.0);
}
