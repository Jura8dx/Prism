#version 330 core

uniform sampler2D texture0;

in vec4 vertexColor;
in mediump vec2 texCoord0;

out vec4 FragColor;

void main()
{
    float d = texture(texture0, texCoord0).r;
    float width = fwidth(d);
    float alpha = smoothstep(0.5 - width, 0.5 + width, d);
    
    if(alpha <= 0.001) discard;
    FragColor = vec4(vertexColor.rgb, vertexColor.a * alpha);
}
