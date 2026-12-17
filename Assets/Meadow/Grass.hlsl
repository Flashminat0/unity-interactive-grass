TEXTURE2D(_Mask);
SAMPLER(sampler_Mask);
CBUFFER_START(UnityPerMaterial)
    float4 _Direction, _Feet;
    float _Strength, _Spacing, _Speed;
    float _Sway, _Phase, _Curve, _Radius;
CBUFFER_END

struct InputDataGrass
{
    float3 root : POSITION;
    float2 uv : TEXCOORD0;
    float2 data : TEXCOORD1;
    float4 color : COLOR;
};

struct Pixel
{
    float4 position : SV_POSITION;
    float2 uv : TEXCOORD0;
    float3 tint : TEXCOORD1;
};

half4 Frag(Pixel i) : SV_Target
{
    float alpha = SAMPLE_TEXTURE2D(_Mask, sampler_Mask, i.uv).a;
    clip(alpha - 0.5);
    float light = lerp(0.27, 2.15, i.uv.y);
    return half4(i.tint * light, 1);
}

float3 Bend(float3 offset, float v)
{
    return offset * v;
}

float2 WindAt(float2 root, float2 dir, float time)
{
    dir /= max(length(dir), 0.0001);
    float along = dot(root, dir);
    float side = dot(root, float2(-dir.y, dir.x));
    along += _Curve * sin(side * 1.6);
    float travel = along - time * _Speed;
    float angle = travel / _Spacing * TWO_PI;
    float gust = 0.5 + 0.5 * cos(angle);
    return dir * gust * _Strength;
}

float2 PushAt(float2 root, out float push)
{
    float2 away = root - _Feet.xz;
    float dist = length(away);
    push = saturate(1 - dist / _Radius);
    push *= saturate(1 - _Feet.w / 0.6);
    if (dist < 0.001) return 0;
    return away / dist * push * 0.45;
}

Pixel Vert(InputDataGrass i)
{
    float3 root = TransformObjectToWorld(i.root);
    float3 view = TransformWorldToView(root);
    float size = i.data.x;
    float phase = i.data.y * _Phase;
    float time = _Time.y;
    float sway = sin(time * 1.4 + phase) * _Sway;
    float2 wind = WindAt(root.xz, _Direction.xy, time);
    float push;
    float2 force = PushAt(root.xz, push);
    float2 lean = wind + float2(sway, 0) + force;
    float3 offset = float3(lean.x, 0, lean.y) * size;
    offset = mul((float3x3)UNITY_MATRIX_V, offset);

    view.x += (i.uv.x - 0.5) * size;
    view.y += i.uv.y * size * (1 - 0.45 * push);
    view += Bend(offset, i.uv.y);

    Pixel o;
    o.position = mul(UNITY_MATRIX_P, float4(view, 1));
    o.uv = i.uv;
    o.tint = i.color.rgb;
    return o;
}
