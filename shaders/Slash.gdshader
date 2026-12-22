shader_type canvas_item;

uniform sampler2D noise_tex : repeat_enable, filter_linear;
uniform vec4 slash_color : source_color = vec4(0.6, 0.9, 1.0, 1.0);
uniform vec4 core_color : source_color = vec4(1.0, 1.0, 1.0, 1.0);

uniform float inner_radius : hint_range(0.0, 1.0) = 0.25;
uniform float outer_radius : hint_range(0.0, 1.0) = 0.5;
uniform float arc_angle : hint_range(0.0, 6.28318) = 3.14159;

uniform float progress : hint_range(0.0, 1.0) = 0.0;
uniform float erosion : hint_range(0.0, 1.0) = 0.2;
uniform vec2 noise_tiling = vec2(2.0, 1.0);

void fragment() {
	vec2 centered = UV - vec2(0.5);
	float dist = length(centered);
	float angle = atan(centered.y, centered.x);

	float ring_mask = smoothstep(inner_radius, inner_radius + 0.03, dist)
					* (1.0 - smoothstep(outer_radius - 0.03, outer_radius, dist));
	float half_arc = arc_angle * 0.5;
	float arc_pos = (angle + half_arc) / arc_angle;
	float arc_bounds = step(0.0, arc_pos) * step(arc_pos, 1.0);

	float head = 1.0 - smoothstep(progress - 0.1, progress, arc_pos);
	float tail = smoothstep(progress - 0.65, progress - 0.15, arc_pos);
	float swipe_mask = head * tail * arc_bounds;

	float radial_t = clamp((dist - inner_radius) / max(outer_radius - inner_radius, 0.001), 0.0, 1.0);
	vec2 polar_uv = vec2(arc_pos - progress * 0.8, radial_t) * noise_tiling;
	float noise_val = texture(noise_tex, polar_uv).r;

	float shape = ring_mask * swipe_mask * noise_val;
	float alpha = smoothstep(erosion, erosion + 0.15, shape);

	float core = smoothstep(erosion + 0.25, erosion + 0.45, shape);
	vec3 final_rgb = mix(slash_color.rgb, core_color.rgb, core);

	COLOR = vec4(final_rgb, alpha* slash_color.a);
}
