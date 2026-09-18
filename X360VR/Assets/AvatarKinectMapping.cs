using UnityEngine;
using System;

public class AvatarKinectMapping : MonoBehaviour
{
    // Avatar materials
    public Material m_bodyOpaque;
    public Material m_bodyTransparent;
    public Material m_bodyShinyOpaque;
    public Material m_bodyShinyTransparent;
    public Material m_headOpaque;

#if UNITY_XBOX360

    // Avatar model
    private X360AvatarModel m_model;
    private X360AvatarMapper m_mapper;
	private X360AvatarPose m_pose;
    private int m_state;
    //Kinect stream and texture it returns
    private KinectImageStream stream;
    private Texture streamTexture;
    private uint activePlayer;
    private MeshFilter m_meshFilter;
    private SkinnedMeshRenderer m_skinned;
		
    public void Start()
    {
        KinectCore.Start(KinectSyncMode.Lazy);
        m_state = 0;
        // Request an avatar at start
        try
        {
            X360Avatars.RequestRandomAvatar(X360AvatarBodyType.All, OnAvatarLoaded);
			m_pose = new X360AvatarPose();
        }
        catch (Exception e)
        {
            Debug.LogError(e.Message); // Avatar system not initialized?
        }

        m_meshFilter = gameObject.AddComponent<MeshFilter>();
        m_skinned = gameObject.AddComponent<SkinnedMeshRenderer>();
    }

    void UpdateKinect()
    {
        switch (m_state)
        {
            case 0:
                {
                    if (KinectCore.IsInitialized())
                    {
                        KinectIdentity.SetPaused(true);
                        stream = KinectImageStream.Create(KinectImageStreamType.Color);
                        m_state++;
                    }
                }
                break;
            case 1:
                {
                    if (KinectIdentity.IsPaused())
                        m_state++;
                }
                break;
            case 2:
                {
                    if (stream != null)
                        streamTexture = stream.GetTexture();

                    for (uint i = 0; i < KinectSkeleton.LimitMaxSkeletons; ++i)
                    {
                        KinectSkeletonData skeleton = KinectSkeleton.GetSkeletonData(i);
                        if (skeleton.trackingState == KinectSkeletonTrackingState.Tracked)
                            activePlayer = skeleton.trackingId;
                    }
                }
                break;
        }
    }

    public void Update()
	{
        UpdateKinect();		
		UpdateAvatar();
	}

    void SetMaterialProperties(X360AvatarModel model, int batch, Material mat)
    {
        for (uint pi = 0; pi < 20; ++pi)
        {
            X360AvatarShaderParam param = model.getShaderParam(batch, pi);
            if (param.Type == X360AvatarShaderParamType.PixelConstant)
            {
                switch (param.Usage)
                {
                    case X360AvatarShaderParamUsage.PixelConstantColorCustom0:
                        mat.SetVector("CustomColor1", param.Data.Float4);
                        break;
                    case X360AvatarShaderParamUsage.PixelConstantColorCustom1:
                        mat.SetVector("CustomColor2", param.Data.Float4);
                        break;
                    case X360AvatarShaderParamUsage.PixelConstantColorCustom2:
                        mat.SetVector("CustomColor3", param.Data.Float4);
                        break;


                    case X360AvatarShaderParamUsage.PixelConstantColorSkin:
                        mat.SetVector("SkinTone", param.Data.Float4);
                        break;
                    case X360AvatarShaderParamUsage.PixelConstantColorHair:
                        mat.SetVector("Hair", param.Data.Float4);
                        break;
                    case X360AvatarShaderParamUsage.PixelConstantColorMouth:
                        mat.SetVector("MouthTone", param.Data.Float4);
                        break;
                    case X360AvatarShaderParamUsage.PixelConstantColorIris:
                        mat.SetVector("IrisTone", param.Data.Float4);
                        break;
                    case X360AvatarShaderParamUsage.PixelConstantColorEyebrow:
                        mat.SetVector("EyeBrowTone", param.Data.Float4);
                        break;
                    case X360AvatarShaderParamUsage.PixelConstantColorEyeShadow:
                        mat.SetVector("EyeShadowTone", param.Data.Float4);
                        break;
                    case X360AvatarShaderParamUsage.PixelConstantColorFacialHair:
                        mat.SetVector("FacialHair", param.Data.Float4);
                        break;
                    case X360AvatarShaderParamUsage.PixelConstantColorSkinFeature1:
                        mat.SetVector("SkinFeature1Tone", param.Data.Float4);
                        break;
                    case X360AvatarShaderParamUsage.PixelConstantColorSkinFeature2:
                        mat.SetVector("SkinFeature2Tone", param.Data.Float4);
                        break;


                    case X360AvatarShaderParamUsage.PixelConstantReflectivity:
                        mat.SetVector("Reflectivity", param.Data.Float4);
                        break;
                    case X360AvatarShaderParamUsage.PixelConstantTransparency:
                        mat.SetVector("Transparency", param.Data.Float4);
                        break;
                    case X360AvatarShaderParamUsage.PixelConstantColorRimLight:
                        mat.SetVector("ColorRimLight", param.Data.Float4);
                        break;
                }
            }
            else if (param.Type == X360AvatarShaderParamType.VertexConstant)
            {
            }
            else if (param.Type == X360AvatarShaderParamType.Texture)
            {
                switch (param.Usage)
                {
                    // Opaque and transparent (non-shiny)
                    case X360AvatarShaderParamUsage.TextureColor:
                        if (param.Data.TextureUvIndex != 0)
                            throw new Exception("Incorrect texture UV index for TextureColor.");
                        mat.SetTexture("ColorTex", model.getTexture(param.Data.TextureIndex, 0));
                        break;
                    case X360AvatarShaderParamUsage.TextureIntensity:
                        if (param.Data.TextureUvIndex != 1)
                            throw new Exception("Incorrect texture UV index for TextureIntensity.");
                        mat.SetTexture("IntensityTex", model.getTexture(param.Data.TextureIndex, 0));
                        break;
                    case X360AvatarShaderParamUsage.TextureDecal:
                        if (param.Data.TextureUvIndex != 2)
                            throw new Exception("Incorrect texture UV index for TextureDecal.");
                        mat.SetTexture("DecalTex", model.getTexture(param.Data.TextureIndex, 0));
                        break;

                    // Opaque and transparent (shiny)
                    case X360AvatarShaderParamUsage.TextureReflection:
                        if (param.Data.TextureUvIndex != 2)
						{
                            //throw new Exception("Incorrect texture UV index for TextureReflection");
                            //Note: randomly generated Avatars sometimes map reflection onto an invalid UV index. UNDER INVESTIGATION!
						}
						else
						{
							mat.SetTexture("EnvMapTex", model.getTexture(param.Data.TextureIndex, 0));
						}
                        break;

                    // Head
                    case X360AvatarShaderParamUsage.TextureSkinFeatures:
                        if (param.Data.TextureUvIndex != 0)
                            throw new Exception("Incorrect texture UV index for TextureSkinFeatures.");
                        mat.SetTexture("SkinFeaturesTex", model.getTexture(param.Data.TextureIndex, 0));
                        break;
                    case X360AvatarShaderParamUsage.TextureFacialHair:
                        if (param.Data.TextureUvIndex != 1)
                            throw new Exception("Incorrect texture UV index for TextureFacialHair.");
                        mat.SetTexture("FacialHairTex", model.getTexture(param.Data.TextureIndex, 0));
                        break;
                    case X360AvatarShaderParamUsage.TextureEyebrowLeft:
                    case X360AvatarShaderParamUsage.TextureEyebrowRight:
                        if (param.Data.TextureUvIndex != 2)
                            throw new Exception("Incorrect texture UV index for TextureEyebrow.");
                        mat.SetTexture("EyeBrowTex", model.getTexture(param.Data.TextureIndex, 0));
                        break;
                    case X360AvatarShaderParamUsage.TextureEyeLeft:
                    case X360AvatarShaderParamUsage.TextureEyeRight:
                        if (param.Data.TextureUvIndex != 3)
                            throw new Exception("Incorrect texture UV index for TextureEye.");
                        mat.SetTexture("EyeTex", model.getTexture(param.Data.TextureIndex, 0));
                        break;
                    case X360AvatarShaderParamUsage.TextureMouth:
                        if (param.Data.TextureUvIndex != 4)
                            throw new Exception("Incorrect texture UV index for TextureMouth.");
                        mat.SetTexture("MouthTex", model.getTexture(param.Data.TextureIndex, 0));
                        break;
                    case X360AvatarShaderParamUsage.TextureEyeShadow:
                        if (param.Data.TextureUvIndex != 5)
                            throw new Exception("Incorrect texture UV index for TextureEyeShadow.");
                        mat.SetTexture("EyeShadowTex", model.getTexture(param.Data.TextureIndex, 0));
                        break;
                }
            } // type
        } // for
    }

    Material CreateAvatarMaterialForShaderType(X360AvatarBatchShaderType shaderType)
    {
        Material mat;

        switch (shaderType)
        {
            case X360AvatarBatchShaderType.BodyOpaque:
                mat = new Material(m_bodyOpaque);
                break;
            case X360AvatarBatchShaderType.BodyTransparent:
                mat = new Material(m_bodyTransparent);
                break;
            case X360AvatarBatchShaderType.BodyShinyOpaque:
                mat = new Material(m_bodyShinyOpaque);
                break;
            case X360AvatarBatchShaderType.BodyShinyTransparent:
                mat = new Material(m_bodyShinyTransparent);
                break;
            case X360AvatarBatchShaderType.HeadOpaque:
                mat = new Material(m_headOpaque);
                break;
            default:
                throw new Exception("Unknown type.");
        }

        return mat;
    }

    void OnAvatarLoaded(X360AvatarModel model, IntPtr avatarAssets)
    {
        if (model == null) 
            return;

        m_model = model;
        m_mapper = X360AvatarMapper.Create(model);
        m_mapper.SetKinectTrackingID(activePlayer);

        // Setup materials
        Material[] materials = new Material[model.batchCount];
        for (int bi = 0; bi < model.batchCount; ++bi)
        {
            X360AvatarBatchShaderType shaderType = model.getBatchShaderType(bi);
            Material mat = CreateAvatarMaterialForShaderType(shaderType);
            SetMaterialProperties(model, bi, mat);
            materials[bi] = mat;
        }

        m_meshFilter.mesh = model.mesh;
        m_skinned.sharedMesh = model.mesh;
        m_skinned.materials = materials;

        // Initial update
        UpdateAvatar();
    }
	
	void UpdateAvatar()
	{
	    if (m_model == null || m_skinned == null || streamTexture == null) 
            return;
	    m_mapper.SetKinectTrackingID(activePlayer);
	    m_mapper.Blend(m_pose);
	    m_model.ApplyToRenderer(m_skinned, m_pose);
	}

    public void OnGUI()
    {
        if (streamTexture != null)
            GUI.DrawTexture(new Rect(25, 265, 320, -240), streamTexture);
    }
#endif

}
