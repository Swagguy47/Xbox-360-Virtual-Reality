float4 CustomColor1;
float4 CustomColor2;
float4 CustomColor3;

float4 SkinTone;
float4 Hair;
float4 MouthTone;
float4 IrisTone;
float4 EyeBrowTone;
float4 EyeShadowTone;
float4 FacialHair;
float4 SkinFeature1Tone;
float4 SkinFeature2Tone;

float4 Reflectivity;
float4 Transparency;
float4 ColorRimLight;

float3 InterpolateIntensity(float value, float3 colour)
{
	// 0->Black
	// 1->colour
	return value * colour;
}

float4 FaceShader(
	float4 skinFeatures,
	float4 facialHair,
	float4 eyeBrow,
	float4 eye,
	float4 mouth,
	float4 eyeShadow)
{
	const float4 white = { 1, 1, 1, 1 };
	
	// Intensity mapping
	skinFeatures.rgb = 
		InterpolateIntensity(skinFeatures.r, SkinFeature1Tone) + 
		InterpolateIntensity(skinFeatures.g, SkinFeature2Tone) + 
		InterpolateIntensity(skinFeatures.b, SkinTone);
	eyeBrow.rgb = 
		InterpolateIntensity(eyeBrow.r, EyeBrowTone) +
		InterpolateIntensity(eyeBrow.g, white) +
		InterpolateIntensity(eyeBrow.b, SkinTone);
	eye.rgb = 
		InterpolateIntensity(eye.r, IrisTone) + 
		InterpolateIntensity(eye.g, white) + 
		InterpolateIntensity(eye.b, SkinTone);
	mouth.rgb = 
		InterpolateIntensity(mouth.r, MouthTone) +
		InterpolateIntensity(mouth.g, white) +
		InterpolateIntensity(mouth.b, SkinTone);
	facialHair.rgb = 
		InterpolateIntensity(facialHair.r, FacialHair) +
		InterpolateIntensity(facialHair.g, white) +
		InterpolateIntensity(facialHair.b, SkinTone);
	eyeShadow.rgb = 
		InterpolateIntensity(eyeShadow.r, EyeShadowTone);
	
	float4 currentColour;
	
	currentColour.rgb = SkinTone.rgb;
	currentColour.rgb = lerp(currentColour.rgb, skinFeatures.rgb, skinFeatures.a);
	currentColour.rgb = lerp(currentColour.rgb, eyeShadow.rgb, eyeShadow.a);
	currentColour.rgb = lerp(currentColour.rgb, mouth.rgb, mouth.a);
	currentColour.rgb = lerp(currentColour.rgb, eye.rgb, eye.a);
	currentColour.rgb = lerp(currentColour.rgb, facialHair.rgb, facialHair.a);
	currentColour.rgb = lerp(currentColour.rgb, eyeBrow.rgb, eyeBrow.a);

	currentColour.a = 1;
	
	return currentColour;
}

float3 IntensityMap(float3 baseColour, float4 intensityMap)
{
	intensityMap.rgb = 
		InterpolateIntensity(intensityMap.r, CustomColor1.rgb) +
		InterpolateIntensity(intensityMap.g, CustomColor2.rgb) + 
		InterpolateIntensity(intensityMap.b, CustomColor3.rgb);
	return lerp(baseColour.rgb, intensityMap.rgb, intensityMap.a);
}

float3 EnvironmentMap(sampler2D envmap, float3 normal)
{
    float2 coord;
    
    coord.x = 0.5 + normal.x * 0.5;
    coord.y = 0.5 - normal.y * 0.5;
    
    return tex2D(envmap, coord);
}

float3 RimLighting(float3 viewNormal, float3 viewPosition)
{
    float3	rimLight;
    float3	viewDirection;
    
    float rimLightPower = ColorRimLight.w;
    
    viewDirection = -normalize( viewPosition );
    float NdotV = saturate( dot( viewNormal, viewDirection ) );
    
    rimLight = pow( 1 - NdotV, rimLightPower );
    rimLight *= ColorRimLight;
    
    return rimLight;
}
