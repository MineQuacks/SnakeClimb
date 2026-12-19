shader_type canvas_item;
uniform vec4 outline_color : source_color = vec4(0.0, 0.0, 0.0, 1.0);
uniform float border_ratio : hint_range(0.0, 0.5) = 0.2;

void fragment() {
    if (UV.y < border_ratio || UV.y > 1.0 - border_ratio) {
        COLOR = outline_color;
    }
}
