shader_type canvas_item;

uniform sampler2D noise_tex : repeat_enable, filter_linear;
uniform sampler2D color_gradient : source_color, filter_linear, repeat_enable;

uniform float inner_radius : hint_range(0.0, 1.0) = 0.25;
uniform float outer_radius : hint_range(0.0, 1.0) = 0.5;
uniform float arc_angle : hint_range(0.0, 6.28318) = 3.14159;
uniform float slash_length : hint_range(0.05, 1.0) = 0.65;
uniform float tail_taper : hint_range(0.1, 3.0) = 1.2;

uniform float progress : hint_range(0.0, 1.0) = 0.0;
uniform float erosion : hint_range(0.0, 1.0) = 0.2;
uniform vec2 noise_tiling = vec2(2.0, 1.0);

uniform float core_intensity : hint_range(1.0, 10.0) = 3.0;
uniform float core_threshold : hint_range(0.0, 1.0) = 0.45;

void fragment() {
	vec2 centered = UV - vec2(0.5);
	float dist = length(centered);

	float angle = atan(centered.y, centered.x);
	float half_arc = arc_angle * 0.5;
	float arc_pos = (angle + half_arc) / arc_angle;
	float arc_bounds = step(0.0, arc_pos) * step(arc_pos, 1.0);

	float tail_start = max(0.0, progress - slash_length);
	float current_span = max(progress - tail_start, 0.0001);

	float slash_t = clamp((arc_pos - tail_start) / current_span, 0.0, 1.0);
	float taper_factor = pow(slash_t, tail_taper);

	float safe_outer = min(outer_radius, 0.48);
	float dynamic_inner = mix(safe_outer, inner_radius, taper_factor);
	float ring_mask = smoothstep(dynamic_inner - 0.02, dynamic_inner + 0.02, dist)
					* (1.0 - smoothstep(safe_outer - 0.03, safe_outer, dist));

	float head = 1.0 - smoothstep(progress - 0.06, progress, arc_pos);
	float tail = smoothstep(tail_start, tail_start + current_span * 0.35, arc_pos);
	float swipe_mask = head * tail * arc_bounds;

	float radial_t = clamp((dist - inner_radius) / max(outer_radius - inner_radius, 0.001), 0.0, 1.0);
	vec2 polar_uv = vec2(arc_pos - progress * 0.8, radial_t) * noise_tiling;
	float noise_val = texture(noise_tex, polar_uv).r;

	float shape = ring_mask * swipe_mask * noise_val;
	float alpha = smoothstep(erosion, erosion + 0.15, shape);

	vec4 grad_color = texture(color_gradient, vec2(slash_t, 0.5));

	float core_mask = smoothstep(core_threshold, core_threshold + 0.25, shape * taper_factor);
	vec3 final_rgb = grad_color.rgb * mix(1.0 , core_intensity, core_mask);

	COLOR = vec4(final_rgb, alpha * grad_color.a);
}
