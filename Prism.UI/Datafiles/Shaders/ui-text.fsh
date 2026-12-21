#version 330 core

uniform sampler2D texture0;

in vec4 vertexColor;
in mediump vec2 texCoord0;

out vec4 FragColor;

void main()
{
    float s = texture(texture0, texCoord0).r;
    
	FragColor = vec4(vertexColor.rgb, s);
    // FragColor = vec4(s, s, s, 1.0);
}
