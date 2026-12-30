// Fur of BadMonsters: like the material in the file, but it sways. Set by fur.gd.
shader_type spatial;
render_mode cull_disabled;

uniform sampler2D hair : source_color, filter_linear_mipmap_anisotropic;
uniform float wind = 0.25;
// How far a soft spring tied to the monster is behind it, in metres of the world.
uniform vec3 pull = vec3(0.0);

void vertex() {
	// UV2: how many metres this point can be blown aside, and a number that tells the strips apart.
	float far = UV2.x;
	if (far > 0.0) {
		vec3 at = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
		vec3 up = normalize(mat3(MODEL_MATRIX) * NORMAL);
		vec3 aside = pull * far / (far + length(pull));
		float gust = 0.45 + 0.35 * sin(TIME * 1.3 - dot(at.xz, vec2(1.1, 0.5))) + 0.20 * sin(TIME * 3.1 + at.y * 2.0 + UV2.y * 2.0);
		aside += (vec3(0.90, 0.10, 0.42) * gust + vec3(-0.42, 0.25, 0.90) * 0.22 * sin(TIME * (4.0 + UV2.y * 3.0) + UV2.y * 40.0)) * far * wind;
		aside -= up * min(dot(aside, up), 0.0) * 0.85; // not into the skin
		VERTEX += inverse(mat3(MODEL_MATRIX)) * aside;
	}
}

void fragment() {
	vec4 lock = texture(hair, UV);
	ALBEDO = lock.rgb * COLOR.rgb;
	ALPHA = lock.a;
	ALPHA_SCISSOR_THRESHOLD = 0.4;
	ROUGHNESS = 0.75;
	// Both sides are lit like the skin below.
	if (!FRONT_FACING) NORMAL = -NORMAL;
}
