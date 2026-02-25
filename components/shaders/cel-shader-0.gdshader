shader_type spatial;
render_mode cull_front, unshaded; // Магия: выворачиваем меш и убираем тени

uniform vec4 outline_color : source_color = vec4(0, 0, 0, 1);
uniform float thickness = 0.05; // Толщина линии

void vertex() {
	// Раздуваем меш по направлению нормалей
	VERTEX += NORMAL * thickness;
}

void fragment() {
	ALBEDO = outline_color.rgb;
}