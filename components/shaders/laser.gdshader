shader_type spatial;
render_mode blend_add, unshaded, cull_disabled;

uniform vec4 color : source_color = vec4(1.0, 0.0, 0.0, 1.0);
uniform float brightness : hint_range(0.0, 20.0) = 15.0;
uniform bool invert_fade = false;

void fragment() {
    // У CylinderMesh UV.y идет вдоль высоты.
    // Если не работает 1.0 - UV.y, пробуем просто UV.y
    float gradient = invert_fade ? UV.y : 1.0 - UV.y;
    
    // Делаем затухание более резким через pow
    float fade = pow(clamp(gradient, 0.0, 9.8), 14.0);
    
    ALBEDO = color.rgb * brightness;
    ALPHA = fade * color.a;
}