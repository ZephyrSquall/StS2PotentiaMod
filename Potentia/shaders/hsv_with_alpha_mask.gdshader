shader_type canvas_item;

// This shader is almost a direct copy of the base game's hsv.gdshader, with two differences: Code related to handling
// the modulated color is removed as this is irrelevant to my use case, and extra code that masks the color changing
// effect depending on the transparency has been added (this is so the big icon view for relics doesn't change the color
// of the border).

uniform float h = 1;
uniform float s = 1;
uniform float v = 1;
uniform float alpha_threshold = 0.7;

void fragment() {
    mat3 RGB_to_YIQ = mat3(
        vec3(0.2989,  0.5959,  0.2115),
        vec3(0.5870, -0.2774, -0.5229),
        vec3(0.1140, -0.3216,  0.3114));

    vec4 orig = texture(TEXTURE, UV);
    vec4 col = orig;

    col.rgb = RGB_to_YIQ * col.rgb;
    float hue = 1.0 - h;
    hue = mix(0, 6.283185, hue);

    float sin_hue = sin(hue);
    float cos_hue = cos(hue);
    mat3 hue_shift = mat3(
        vec3(1.0, 0, 0),
        vec3(0, cos_hue, -sin_hue),
        vec3(0, sin_hue, cos_hue));
    col.rgb *= hue_shift;

    mat3 sat_shift = mat3(
        vec3(1.0, 0, 0),
        vec3(0, s, 0),
        vec3(0, 0, s));
    col.rgb = sat_shift * col.rgb;

    col.rgb = mix(vec3(0,0,0), col.rgb, v);

    col.rgb = inverse(RGB_to_YIQ) * col.rgb;
    
    // This is the added code to adjust how much of the color adjustment is applied based on transparency.
    float mask = smoothstep(alpha_threshold - 0.1, alpha_threshold, orig.a);
    COLOR = vec4(mix(orig.rgb, col.rgb, mask), orig.a);
}