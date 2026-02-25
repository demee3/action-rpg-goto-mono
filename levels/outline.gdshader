shader_type canvas_item;

// Это магия, которая берет картинку из 3D мира под ColorRect
uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_nearest;

void fragment() {
    vec2 uv = SCREEN_UV;
    vec4 color = texture(screen_texture, uv);

    // Простейшая проверка: делаем картинку чуть темнее, чтобы убедиться, что шейдер видит мир
    // COLOR = color * 0.5;

    // А это база для обводки (анализ соседних пикселей)
    float size_x = SCREEN_PIXEL_SIZE.x * 3.0;
    float size_y = SCREEN_PIXEL_SIZE.y * 3.0;

    vec4 col_up = texture(screen_texture, uv + vec2(0, size_y));
    vec4 col_down = texture(screen_texture, uv - vec2(0, size_y));
    vec4 col_left = texture(screen_texture, uv + vec2(size_x, 0));
    vec4 col_right = texture(screen_texture, uv - vec2(size_x, 0));

    // Если цвета соседей сильно отличаются от текущего — это край
    float edge = abs(color.r - col_up.r) + abs(color.r - col_down.r);

    if (edge > 0.1) {
        COLOR = vec4(0, 0, 0, 1); // Рисуем черный контур
    } else {
        COLOR = color; // Оставляем как было
    }
}