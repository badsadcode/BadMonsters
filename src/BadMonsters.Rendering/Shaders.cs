namespace BadMonsters.Rendering;

internal static class Shaders
{
    public const string Vertex = """
        layout(location=0) in vec3 aPosition; layout(location=1) in vec3 aNormal; layout(location=2) in vec4 aTangent; layout(location=3) in vec2 aUv;
        layout(location=4) in vec4 aWeights; layout(location=5) in uvec4 aBones; layout(location=6) in vec3 aColor; layout(location=7) in vec2 aSway;
        uniform mat4 uBones[64]; uniform int uPosed;
        uniform mat4 uFollow[64]; uniform int uFollows; uniform int uFur; uniform float uWind; uniform float uTime;
        uniform mat4 uViewProjection; uniform mat4 uModel;
        out vec3 vWorld; out vec3 vNormal; out vec4 vTangent; out vec2 vUv; out vec3 vColor;
        void main() {
            mat4 model = uModel;
            if (uPosed == 1) model = uModel * (uBones[aBones.x] * aWeights.x + uBones[aBones.y] * aWeights.y + uBones[aBones.z] * aWeights.z + uBones[aBones.w] * aWeights.w);
            vec4 world = model * vec4(aPosition, 1.0);
            if (uFur > 0 && aSway.x > 0.0) {
                // What the bone does reaches the tip late. It never goes farther than its length allows, nor into the skin.
                vec3 aside = vec3(0.0), up = normalize(mat3(model) * aNormal);
                if (uFollows == 1) {
                    mat4 late = uModel * (uFollow[aBones.x] * aWeights.x + uFollow[aBones.y] * aWeights.y + uFollow[aBones.z] * aWeights.z + uFollow[aBones.w] * aWeights.w);
                    aside = (late * vec4(aPosition, 1.0)).xyz - world.xyz;
                    aside *= aSway.x / (aSway.x + length(aside));
                }
                float gust = 0.45 + 0.35 * sin(uTime * 1.3 - dot(world.xz, vec2(1.1, 0.5))) + 0.20 * sin(uTime * 3.1 + world.y * 2.0 + aSway.y * 2.0);
                aside += (vec3(0.90, 0.10, 0.42) * gust + vec3(-0.42, 0.25, 0.90) * 0.22 * sin(uTime * (4.0 + aSway.y * 3.0) + aSway.y * 40.0)) * aSway.x * uWind;
                world.xyz += aside - up * min(dot(aside, up), 0.0) * 0.85;
            }
            vWorld = world.xyz; vNormal = mat3(model) * aNormal; vTangent = vec4(mat3(model) * aTangent.xyz, aTangent.w); vUv = aUv; vColor = aColor;
            gl_Position = uViewProjection * world;
        }
        """;

    private const string Common = """
        in vec3 vWorld; in vec3 vNormal; in vec4 vTangent; in vec2 vUv;
        uniform highp sampler2DShadow uShadow; uniform mat4 uLight; uniform vec3 uSun; uniform vec3 uEye; uniform float uTexel;
        out vec4 oColor;
        float shadow(vec3 at, vec3 n) {
            vec3 s = (uLight * vec4(at + n * uTexel * 2.5, 1.0)).xyz * 0.5 + 0.5;
            if (any(lessThan(s, vec3(0.0))) || any(greaterThan(s, vec3(1.0)))) return 1.0;
            vec2 px = 1.3 / vec2(textureSize(uShadow, 0));
            float sum = 0.0;
            for (int y = -2; y <= 2; y++) for (int x = -2; x <= 2; x++) sum += texture(uShadow, vec3(s.xy + vec2(x, y) * px, s.z - 0.0008));
            return sum / 25.0;
        }
        vec3 finish(vec3 c) { c = (c * (2.51 * c + 0.03)) / (c * (2.43 * c + 0.59) + 0.14); return pow(clamp(c, 0.0, 1.0), vec3(1.0 / 2.2)); }
        """;

    /// <summary>A plain glTF material, so that the picture promises nothing a game engine does not keep.</summary>
    public const string Fragment = Common + """

        uniform sampler2D uColor; uniform sampler2D uNormal; uniform sampler2D uSurface; uniform sampler2D uGlow; uniform int uGlows; uniform float uDay; uniform int uMode; uniform vec3 uTint; uniform int uFur; uniform int uClear; in vec3 vColor;
        float ggx(float nh, float a) { float a2 = a * a, q = nh * nh * (a2 - 1.0) + 1.0; return a2 / (3.1416 * q * q); }
        void main() {
            if (uMode == 1) { oColor = vec4(uTint, 1.0); return; }
            vec3 n = normalize(vNormal), smoothN = n, base = uTint, view = normalize(uEye - vWorld);
            float rough = 0.75, open = 1.0, metal = 0.0, alpha = 1.0;
            if (uMode == 0 || uMode == 4) {
                vec3 s = texture(uSurface, vUv).rgb; rough = s.g; open = s.r; metal = s.b;
                vec3 t = normalize(vTangent.xyz), b = cross(n, t) * vTangent.w, bump = texture(uNormal, vUv).xyz * 2.0 - 1.0;
                n = normalize(t * bump.x + b * bump.y + n * bump.z);
                if (uMode == 0) base = texture(uColor, vUv).rgb;
            }
            if (uClear == 1) alpha = texture(uColor, vUv).a;
            if (uMode == 3) {
                vec2 c = floor(vUv * 64.0); float k = mod(c.x + c.y, 2.0);
                vec2 big = floor(vUv * 8.0);
                base = mix(vec3(0.75), 0.25 + 0.6 * fract(vec3(big.x * 0.37 + big.y * 0.11, big.y * 0.29 + big.x * 0.53, big.x * 0.71 + big.y * 0.43)), k);
            }
            if (uFur > 0) {
                vec4 hair = texture(uColor, vUv);
                alpha = clamp((hair.a - 0.4) / max(fwidth(hair.a), 0.001) + 0.5, 0.0, 1.0);
                if (alpha < 0.05) discard;
                rough = 0.75; base = uFur == 1 ? hair.rgb * vColor : uTint * hair.rgb * 1.6;
            }
            float lit = shadow(vWorld, smoothN), sun = max(dot(n, uSun), 0.0) * lit;
            vec3 back = normalize(vec3(0.75, 0.35, -0.65)); float rim = max(dot(n, back), 0.0);
            vec3 ambient = mix(vec3(0.17, 0.15, 0.135), vec3(0.42, 0.46, 0.52), n.y * 0.5 + 0.5) * open;
            vec3 sunny = vec3(2.4, 2.18, 1.87), cool = vec3(0.45, 0.55, 0.70);
            // Metal has no colour of its own, it only mirrors: that gets its colour instead.
            vec3 mirror = mix(vec3(0.04), base, metal);
            vec3 light = base * (1.0 - metal) * (ambient + sunny * sun + cool * rim * open);
            float a = rough * rough, nv = max(dot(n, view), 0.03); vec3 h = normalize(view + uSun);
            float g = 0.25 / mix(max(dot(n, uSun), 0.1) * nv + 0.05, 1.0, a);
            light += min(ggx(max(dot(n, h), 0.0), a) * g, 10.0) * mirror * sunny * sun;
            vec3 grazing = mirror + (max(vec3(1.0 - rough), mirror) - mirror) * pow(1.0 - nv, 5.0);
            // What the simple surface hides cannot be mirrored; game engines fade it in the same way.
            vec3 ray = reflect(-view, n); float horizon = clamp(1.0 + dot(ray, smoothN), 0.0, 1.0);
            vec3 around = mix(vec3(0.2, 0.18, 0.16), vec3(0.9, 1.0, 1.15), smoothstep(-0.2, 0.8, ray.y)) * (1.0 - rough * 0.7);
            light += mix(around, mix(around, ambient, rough * 0.5) + cool * rim * 0.3, metal) * grazing * open * horizon * horizon;
            light *= uDay;
            if (uGlows == 1 && (uMode == 0 || uMode == 4)) light += texture(uGlow, vUv).rgb;
            oColor = vec4(finish(light), alpha);
        }
        """;

    public const string Depth = "in vec2 vUv; uniform sampler2D uColor; uniform int uFur; void main() { if (uFur > 0 && texture(uColor, vUv).a < 0.4) discard; }";

    public const string Ground = Common + """

        uniform vec3 uBackground; uniform vec3 uCentre; uniform float uReach; uniform vec3 uTravel; uniform int uGrid; uniform float uDay;
        void main() {
            vec3 base = pow(uBackground, vec3(2.2));
            float lit = shadow(vWorld, vec3(0.0, 1.0, 0.0)), fade = 1.0 - smoothstep(0.4, 1.0, distance(vWorld, uCentre) / uReach);
            if (uGrid == 1) {
                float c = cos(uTravel.y), s = sin(uTravel.y);
                vec2 at = vec2(vWorld.x * c + vWorld.z * s, vWorld.z * c - vWorld.x * s) + uTravel.xz, wide = fwidth(at), line = abs(fract(at + 0.5) - 0.5) / max(wide, vec2(1e-5));
                base *= mix(1.0, 1.55, (1.0 - clamp(min(line.x, line.y) - 0.5, 0.0, 1.0)) * fade * clamp(0.35 / max(wide.x, wide.y), 0.0, 1.0));
            }
            oColor = vec4(pow(base * uDay * mix(1.0, mix(0.30, 1.0, lit), fade), vec3(1.0 / 2.2)), 1.0);
        }
        """;
}
