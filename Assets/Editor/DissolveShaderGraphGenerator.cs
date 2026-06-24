using UnityEngine;
using UnityEditor;
using System;
using System.Text;

public class DissolveShaderGraphGenerator : EditorWindow
{
    [MenuItem("Tools/Dissolve Shader Graph 생성")]
    static void Generate()
    {
        string path = EditorUtility.SaveFilePanelInProject(
            "Dissolve Shader Graph 저장",
            "Dissolve",
            "shadergraph",
            "셰이더 그래프를 저장할 위치를 선택하세요",
            "Assets/Shaders");

        if (string.IsNullOrEmpty(path)) return;

        string content = BuildShaderGraph();
        System.IO.File.WriteAllText(path, content, Encoding.UTF8);
        AssetDatabase.Refresh();
        var asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);
        if (asset != null)
        {
            EditorGUIUtility.PingObject(asset);
            AssetDatabase.OpenAsset(asset);
        }
        Debug.Log($"Dissolve Shader Graph 생성 완료: {path}");
    }

    static string Id() => Guid.NewGuid().ToString("N");

    static string BuildShaderGraph()
    {
        // ====== Generate all object IDs ======
        string graphId = Id();
        string targetId = Id();
        string subTargetId = Id();
        string categoryId = Id();

        // Properties
        string propDissolveAmountId = Id();
        string propNoiseScaleId = Id();
        string propEdgeWidthId = Id();
        string propEdgeColorId = Id();
        string propBaseMapId = Id();

        // Property nodes
        string propNodeDissolveId = Id();
        string propNodeNoiseScaleId = Id();
        string propNodeEdgeWidthId = Id();
        string propNodeEdgeColorId = Id();
        string propNodeBaseMapId = Id();

        // Property node slots (output)
        string slotPropDissolveOut = Id();
        string slotPropNoiseScaleOut = Id();
        string slotPropEdgeWidthOut = Id();
        string slotPropEdgeColorOut = Id();
        string slotPropBaseMapOut = Id();

        // Simple Noise node
        string noiseNodeId = Id();
        string slotNoiseUV = Id();
        string slotNoiseScale = Id(); // input: Scale (slot 1) - actually it's called "Scale" with m_Id=1 but format uses slot index
        string slotNoiseOut = Id();

        // Step node 1 (dissolve mask)
        string step1Id = Id();
        string slotStep1Edge = Id();
        string slotStep1In = Id();
        string slotStep1Out = Id();

        // Subtract node 1 (Amount - EdgeWidth)
        string sub1Id = Id();
        string slotSub1A = Id();
        string slotSub1B = Id();
        string slotSub1Out = Id();

        // Step node 2 (edge outer mask)
        string step2Id = Id();
        string slotStep2Edge = Id();
        string slotStep2In = Id();
        string slotStep2Out = Id();

        // Subtract node 2 (Step2 - Step1 = edge mask)
        string sub2Id = Id();
        string slotSub2A = Id();
        string slotSub2B = Id();
        string slotSub2Out = Id();

        // Multiply node (edge mask * edge color)
        string mulId = Id();
        string slotMulA = Id();
        string slotMulB = Id();
        string slotMulOut = Id();

        // Sample Texture 2D node
        string sampleTexId = Id();
        string slotTexRGBA = Id();
        string slotTexR = Id();
        string slotTexG = Id();
        string slotTexB = Id();
        string slotTexA = Id();
        string slotTexInput = Id();
        string slotTexUV = Id();
        string slotTexSampler = Id();

        // Block nodes (Vertex)
        string blockPosId = Id();
        string slotBlockPos = Id();
        string blockNormId = Id();
        string slotBlockNorm = Id();
        string blockTanId = Id();
        string slotBlockTan = Id();

        // Block nodes (Fragment)
        string blockBaseColorId = Id();
        string slotBlockBaseColor = Id();
        string blockNormalTSId = Id();
        string slotBlockNormalTS = Id();
        string blockMetallicId = Id();
        string slotBlockMetallic = Id();
        string blockSmoothnessId = Id();
        string slotBlockSmoothness = Id();
        string blockEmissionId = Id();
        string slotBlockEmission = Id();
        string blockOcclusionId = Id();
        string slotBlockOcclusion = Id();
        string blockAlphaId = Id();
        string slotBlockAlpha = Id();
        string blockAlphaClipId = Id();
        string slotBlockAlphaClip = Id();

        // Property GUIDs for material reference
        string guidDissolve = Guid.NewGuid().ToString();
        string guidNoiseScale = Guid.NewGuid().ToString();
        string guidEdgeWidth = Guid.NewGuid().ToString();
        string guidEdgeColor = Guid.NewGuid().ToString();
        string guidBaseMap = Guid.NewGuid().ToString();

        var sb = new StringBuilder();

        // ===== GraphData =====
        sb.AppendLine($@"{{
    ""m_SGVersion"": 3,
    ""m_Type"": ""UnityEditor.ShaderGraph.GraphData"",
    ""m_ObjectId"": ""{graphId}"",
    ""m_Properties"": [
        {{ ""m_Id"": ""{propDissolveAmountId}"" }},
        {{ ""m_Id"": ""{propNoiseScaleId}"" }},
        {{ ""m_Id"": ""{propEdgeWidthId}"" }},
        {{ ""m_Id"": ""{propEdgeColorId}"" }},
        {{ ""m_Id"": ""{propBaseMapId}"" }}
    ],
    ""m_Keywords"": [],
    ""m_Dropdowns"": [],
    ""m_CategoryData"": [ {{ ""m_Id"": ""{categoryId}"" }} ],
    ""m_Nodes"": [
        {{ ""m_Id"": ""{blockPosId}"" }},
        {{ ""m_Id"": ""{blockNormId}"" }},
        {{ ""m_Id"": ""{blockTanId}"" }},
        {{ ""m_Id"": ""{blockBaseColorId}"" }},
        {{ ""m_Id"": ""{blockNormalTSId}"" }},
        {{ ""m_Id"": ""{blockMetallicId}"" }},
        {{ ""m_Id"": ""{blockSmoothnessId}"" }},
        {{ ""m_Id"": ""{blockEmissionId}"" }},
        {{ ""m_Id"": ""{blockOcclusionId}"" }},
        {{ ""m_Id"": ""{blockAlphaId}"" }},
        {{ ""m_Id"": ""{blockAlphaClipId}"" }},
        {{ ""m_Id"": ""{propNodeDissolveId}"" }},
        {{ ""m_Id"": ""{propNodeNoiseScaleId}"" }},
        {{ ""m_Id"": ""{propNodeEdgeWidthId}"" }},
        {{ ""m_Id"": ""{propNodeEdgeColorId}"" }},
        {{ ""m_Id"": ""{propNodeBaseMapId}"" }},
        {{ ""m_Id"": ""{noiseNodeId}"" }},
        {{ ""m_Id"": ""{step1Id}"" }},
        {{ ""m_Id"": ""{sub1Id}"" }},
        {{ ""m_Id"": ""{step2Id}"" }},
        {{ ""m_Id"": ""{sub2Id}"" }},
        {{ ""m_Id"": ""{mulId}"" }},
        {{ ""m_Id"": ""{sampleTexId}"" }}
    ],
    ""m_GroupDatas"": [],
    ""m_StickyNoteDatas"": [],
    ""m_Edges"": [
        {{ ""m_OutputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{propNodeNoiseScaleId}"" }}, ""m_SlotId"": 0 }}, ""m_InputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{noiseNodeId}"" }}, ""m_SlotId"": 1 }} }},
        {{ ""m_OutputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{noiseNodeId}"" }}, ""m_SlotId"": 2 }}, ""m_InputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{step1Id}"" }}, ""m_SlotId"": 1 }} }},
        {{ ""m_OutputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{propNodeDissolveId}"" }}, ""m_SlotId"": 0 }}, ""m_InputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{step1Id}"" }}, ""m_SlotId"": 0 }} }},
        {{ ""m_OutputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{propNodeDissolveId}"" }}, ""m_SlotId"": 0 }}, ""m_InputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{sub1Id}"" }}, ""m_SlotId"": 0 }} }},
        {{ ""m_OutputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{propNodeEdgeWidthId}"" }}, ""m_SlotId"": 0 }}, ""m_InputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{sub1Id}"" }}, ""m_SlotId"": 1 }} }},
        {{ ""m_OutputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{sub1Id}"" }}, ""m_SlotId"": 2 }}, ""m_InputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{step2Id}"" }}, ""m_SlotId"": 0 }} }},
        {{ ""m_OutputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{noiseNodeId}"" }}, ""m_SlotId"": 2 }}, ""m_InputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{step2Id}"" }}, ""m_SlotId"": 1 }} }},
        {{ ""m_OutputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{step2Id}"" }}, ""m_SlotId"": 2 }}, ""m_InputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{sub2Id}"" }}, ""m_SlotId"": 0 }} }},
        {{ ""m_OutputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{step1Id}"" }}, ""m_SlotId"": 2 }}, ""m_InputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{sub2Id}"" }}, ""m_SlotId"": 1 }} }},
        {{ ""m_OutputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{sub2Id}"" }}, ""m_SlotId"": 2 }}, ""m_InputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{mulId}"" }}, ""m_SlotId"": 0 }} }},
        {{ ""m_OutputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{propNodeEdgeColorId}"" }}, ""m_SlotId"": 0 }}, ""m_InputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{mulId}"" }}, ""m_SlotId"": 1 }} }},
        {{ ""m_OutputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{mulId}"" }}, ""m_SlotId"": 2 }}, ""m_InputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{blockEmissionId}"" }}, ""m_SlotId"": 0 }} }},
        {{ ""m_OutputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{step1Id}"" }}, ""m_SlotId"": 2 }}, ""m_InputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{blockAlphaId}"" }}, ""m_SlotId"": 0 }} }},
        {{ ""m_OutputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{propNodeBaseMapId}"" }}, ""m_SlotId"": 0 }}, ""m_InputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{sampleTexId}"" }}, ""m_SlotId"": 1 }} }},
        {{ ""m_OutputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{sampleTexId}"" }}, ""m_SlotId"": 0 }}, ""m_InputSlot"": {{ ""m_Node"": {{ ""m_Id"": ""{blockBaseColorId}"" }}, ""m_SlotId"": 0 }} }}
    ],
    ""m_VertexContext"": {{
        ""m_Position"": {{ ""x"": 800.0, ""y"": -200.0 }},
        ""m_Blocks"": [
            {{ ""m_Id"": ""{blockPosId}"" }},
            {{ ""m_Id"": ""{blockNormId}"" }},
            {{ ""m_Id"": ""{blockTanId}"" }}
        ]
    }},
    ""m_FragmentContext"": {{
        ""m_Position"": {{ ""x"": 800.0, ""y"": 100.0 }},
        ""m_Blocks"": [
            {{ ""m_Id"": ""{blockBaseColorId}"" }},
            {{ ""m_Id"": ""{blockNormalTSId}"" }},
            {{ ""m_Id"": ""{blockMetallicId}"" }},
            {{ ""m_Id"": ""{blockSmoothnessId}"" }},
            {{ ""m_Id"": ""{blockEmissionId}"" }},
            {{ ""m_Id"": ""{blockOcclusionId}"" }},
            {{ ""m_Id"": ""{blockAlphaId}"" }},
            {{ ""m_Id"": ""{blockAlphaClipId}"" }}
        ]
    }},
    ""m_PreviewData"": {{
        ""serializedMesh"": {{ ""m_SerializedMesh"": ""{{\""mesh\"":{{\""instanceID\"":0}}}}"", ""m_Guid"": """" }},
        ""preventRotation"": false
    }},
    ""m_Path"": ""Shader Graphs"",
    ""m_GraphPrecision"": 1,
    ""m_PreviewMode"": 2,
    ""m_OutputNode"": {{ ""m_Id"": """" }},
    ""m_SubDatas"": [],
    ""m_ActiveTargets"": [ {{ ""m_Id"": ""{targetId}"" }} ]
}}");

        // ===== URP Target (with Alpha Clip enabled!) =====
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 1,
    ""m_Type"": ""UnityEditor.Rendering.Universal.ShaderGraph.UniversalTarget"",
    ""m_ObjectId"": ""{targetId}"",
    ""m_Datas"": [],
    ""m_ActiveSubTarget"": {{ ""m_Id"": ""{subTargetId}"" }},
    ""m_AllowMaterialOverride"": false,
    ""m_SurfaceType"": 0,
    ""m_ZTestMode"": 4,
    ""m_ZWriteControl"": 0,
    ""m_AlphaMode"": 0,
    ""m_RenderFace"": 2,
    ""m_AlphaClip"": true,
    ""m_CastShadows"": true,
    ""m_ReceiveShadows"": true,
    ""m_DisableTint"": false,
    ""m_Sort3DAs2DCompatible"": false,
    ""m_AdditionalMotionVectorMode"": 0,
    ""m_AlembicMotionVectors"": false,
    ""m_SupportsLODCrossFade"": false,
    ""m_CustomEditorGUI"": """",
    ""m_SupportVFX"": false
}}");

        // ===== URP Lit SubTarget =====
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 2,
    ""m_Type"": ""UnityEditor.Rendering.Universal.ShaderGraph.UniversalLitSubTarget"",
    ""m_ObjectId"": ""{subTargetId}"",
    ""m_WorkflowMode"": 1,
    ""m_NormalDropOffSpace"": 0,
    ""m_ClearCoat"": false,
    ""m_BlendModePreserveSpecular"": true
}}");

        // ===== Category =====
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.CategoryData"",
    ""m_ObjectId"": ""{categoryId}"",
    ""m_Name"": """",
    ""m_ChildObjectList"": [
        {{ ""m_Id"": ""{propDissolveAmountId}"" }},
        {{ ""m_Id"": ""{propNoiseScaleId}"" }},
        {{ ""m_Id"": ""{propEdgeWidthId}"" }},
        {{ ""m_Id"": ""{propEdgeColorId}"" }},
        {{ ""m_Id"": ""{propBaseMapId}"" }}
    ]
}}");

        // ===== Properties =====
        AppendFloatProperty(sb, propDissolveAmountId, "Dissolve Amount", "_Dissolve_Amount", guidDissolve, 0f);
        AppendFloatProperty(sb, propNoiseScaleId, "Noise Scale", "_Noise_Scale", guidNoiseScale, 20f);
        AppendFloatProperty(sb, propEdgeWidthId, "EdgeWidth", "_EdgeWidth", guidEdgeWidth, 0.05f);
        AppendColorProperty(sb, propEdgeColorId, "Edge Color", "_Edge_Color", guidEdgeColor, 1f, 0.5f, 0f, 1f);
        AppendTexture2DProperty(sb, propBaseMapId, "Base Map", "_Base_Map", guidBaseMap);

        // ===== Property Nodes =====
        AppendPropertyNode(sb, propNodeDissolveId, slotPropDissolveOut, propDissolveAmountId, -600f, -100f, "Dissolve Amount", true);
        AppendPropertyNode(sb, propNodeNoiseScaleId, slotPropNoiseScaleOut, propNoiseScaleId, -600f, -200f, "Noise Scale", true);
        AppendPropertyNode(sb, propNodeEdgeWidthId, slotPropEdgeWidthOut, propEdgeWidthId, -600f, 100f, "EdgeWidth", true);
        AppendPropertyNode(sb, propNodeEdgeColorId, slotPropEdgeColorOut, propEdgeColorId, -200f, 350f, "Edge Color", false);
        AppendPropertyNode(sb, propNodeBaseMapId, slotPropBaseMapOut, propBaseMapId, 200f, -100f, "Base Map", false);

        // ===== Simple Noise Node =====
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.SimpleNoiseNode"",
    ""m_ObjectId"": ""{noiseNodeId}"",
    ""m_Group"": {{ ""m_Id"": """" }},
    ""m_Name"": ""Simple Noise"",
    ""m_DrawState"": {{
        ""m_Expanded"": true,
        ""m_Position"": {{ ""serializedVersion"": ""2"", ""x"": -350.0, ""y"": -250.0, ""width"": 208.0, ""height"": 302.0 }}
    }},
    ""m_Slots"": [
        {{ ""m_Id"": ""{slotNoiseUV}"" }},
        {{ ""m_Id"": ""{slotNoiseScale}"" }},
        {{ ""m_Id"": ""{slotNoiseOut}"" }}
    ],
    ""synonyms"": [ ""simplex"" ],
    ""m_Precision"": 0,
    ""m_PreviewExpanded"": true,
    ""m_DismissedVersion"": 0,
    ""m_PreviewMode"": 0,
    ""m_CustomColors"": {{ ""m_SerializableColors"": [] }}
}}");
        AppendUVSlot(sb, slotNoiseUV, 0, "UV", 0);
        AppendVector1Slot(sb, slotNoiseScale, 1, "Scale", 0, 500f, 500f);
        AppendVector1Slot(sb, slotNoiseOut, 2, "Out", 1, 0f, 0f);

        // ===== Step Node 1 =====
        AppendStepNode(sb, step1Id, slotStep1Edge, slotStep1In, slotStep1Out, -100f, -150f);

        // ===== Subtract Node 1 (DissolveAmount - EdgeWidth) =====
        AppendSubtractNode(sb, sub1Id, slotSub1A, slotSub1B, slotSub1Out, -350f, 50f);

        // ===== Step Node 2 =====
        AppendStepNode(sb, step2Id, slotStep2Edge, slotStep2In, slotStep2Out, -100f, 50f);

        // ===== Subtract Node 2 (Step2 - Step1 = edge mask) =====
        AppendSubtractNode(sb, sub2Id, slotSub2A, slotSub2B, slotSub2Out, 150f, 50f);

        // ===== Multiply Node (edge mask * edge color) =====
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.MultiplyNode"",
    ""m_ObjectId"": ""{mulId}"",
    ""m_Group"": {{ ""m_Id"": """" }},
    ""m_Name"": ""Multiply"",
    ""m_DrawState"": {{
        ""m_Expanded"": true,
        ""m_Position"": {{ ""serializedVersion"": ""2"", ""x"": 400.0, ""y"": 200.0, ""width"": 208.0, ""height"": 302.0 }}
    }},
    ""m_Slots"": [
        {{ ""m_Id"": ""{slotMulA}"" }},
        {{ ""m_Id"": ""{slotMulB}"" }},
        {{ ""m_Id"": ""{slotMulOut}"" }}
    ],
    ""synonyms"": [ ""multiplication"", ""times"", ""x"" ],
    ""m_Precision"": 0,
    ""m_PreviewExpanded"": true,
    ""m_DismissedVersion"": 0,
    ""m_PreviewMode"": 0,
    ""m_CustomColors"": {{ ""m_SerializableColors"": [] }}
}}");
        AppendDynamicValueSlot(sb, slotMulA, 0, "A", 0, 0f);
        AppendDynamicValueSlot(sb, slotMulB, 1, "B", 0, 1f);
        AppendDynamicValueSlot(sb, slotMulOut, 2, "Out", 1, 0f);

        // ===== Sample Texture 2D Node =====
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.SampleTexture2DNode"",
    ""m_ObjectId"": ""{sampleTexId}"",
    ""m_Group"": {{ ""m_Id"": """" }},
    ""m_Name"": ""Sample Texture 2D"",
    ""m_DrawState"": {{
        ""m_Expanded"": true,
        ""m_Position"": {{ ""serializedVersion"": ""2"", ""x"": 450.0, ""y"": -200.0, ""width"": 208.0, ""height"": 433.0 }}
    }},
    ""m_Slots"": [
        {{ ""m_Id"": ""{slotTexRGBA}"" }},
        {{ ""m_Id"": ""{slotTexR}"" }},
        {{ ""m_Id"": ""{slotTexG}"" }},
        {{ ""m_Id"": ""{slotTexB}"" }},
        {{ ""m_Id"": ""{slotTexA}"" }},
        {{ ""m_Id"": ""{slotTexInput}"" }},
        {{ ""m_Id"": ""{slotTexUV}"" }},
        {{ ""m_Id"": ""{slotTexSampler}"" }}
    ],
    ""synonyms"": [ ""tex2d"" ],
    ""m_Precision"": 0,
    ""m_PreviewExpanded"": true,
    ""m_DismissedVersion"": 0,
    ""m_PreviewMode"": 0,
    ""m_CustomColors"": {{ ""m_SerializableColors"": [] }},
    ""m_TextureType"": 0,
    ""m_NormalMapSpace"": 0,
    ""m_EnableGlobalMipBias"": true,
    ""m_MipSamplingMode"": 0
}}");
        AppendVector4Slot(sb, slotTexRGBA, 0, "RGBA", 1);
        AppendVector1Slot(sb, slotTexR, 4, "R", 1, 0f, 0f);
        AppendVector1Slot(sb, slotTexG, 5, "G", 1, 0f, 0f);
        AppendVector1Slot(sb, slotTexB, 6, "B", 1, 0f, 0f);
        AppendVector1Slot(sb, slotTexA, 7, "A", 1, 0f, 0f);
        AppendTexture2DInputSlot(sb, slotTexInput, 1, "Texture");
        AppendUVSlot(sb, slotTexUV, 2, "UV", 0);
        AppendSamplerSlot(sb, slotTexSampler, 3, "Sampler");

        // ===== Block Nodes (Vertex) =====
        AppendBlockNode(sb, blockPosId, slotBlockPos, "VertexDescription.Position");
        AppendPositionSlot(sb, slotBlockPos);
        AppendBlockNode(sb, blockNormId, slotBlockNorm, "VertexDescription.Normal");
        AppendNormalSlot(sb, slotBlockNorm, 1, 0);
        AppendBlockNode(sb, blockTanId, slotBlockTan, "VertexDescription.Tangent");
        AppendTangentSlot(sb, slotBlockTan);

        // ===== Block Nodes (Fragment) =====
        AppendBlockNode(sb, blockBaseColorId, slotBlockBaseColor, "SurfaceDescription.BaseColor");
        AppendColorRGBSlot(sb, slotBlockBaseColor, 0, "Base Color", "BaseColor", 2, 0.5f, 0);

        AppendBlockNode(sb, blockNormalTSId, slotBlockNormalTS, "SurfaceDescription.NormalTS");
        AppendNormalSlot(sb, slotBlockNormalTS, 2, 3);

        AppendBlockNode(sb, blockMetallicId, slotBlockMetallic, "SurfaceDescription.Metallic");
        AppendVector1SlotBlock(sb, slotBlockMetallic, 0, "Metallic", "Metallic", 2, 0f);

        AppendBlockNode(sb, blockSmoothnessId, slotBlockSmoothness, "SurfaceDescription.Smoothness");
        AppendVector1SlotBlock(sb, slotBlockSmoothness, 0, "Smoothness", "Smoothness", 2, 0.5f);

        AppendBlockNode(sb, blockEmissionId, slotBlockEmission, "SurfaceDescription.Emission");
        AppendColorRGBSlot(sb, slotBlockEmission, 0, "Emission", "Emission", 2, 0f, 1);

        AppendBlockNode(sb, blockOcclusionId, slotBlockOcclusion, "SurfaceDescription.Occlusion");
        AppendVector1SlotBlock(sb, slotBlockOcclusion, 0, "Ambient Occlusion", "Occlusion", 2, 1f);

        AppendBlockNode(sb, blockAlphaId, slotBlockAlpha, "SurfaceDescription.Alpha");
        AppendVector1SlotBlock(sb, slotBlockAlpha, 0, "Alpha", "Alpha", 2, 1f);

        AppendBlockNode(sb, blockAlphaClipId, slotBlockAlphaClip, "SurfaceDescription.AlphaClipThreshold");
        AppendVector1SlotBlock(sb, slotBlockAlphaClip, 0, "Alpha Clip Threshold", "AlphaClipThreshold", 2, 0.5f);

        return sb.ToString();
    }

    static void AppendFloatProperty(StringBuilder sb, string id, string name, string refName, string guid, float val)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 1,
    ""m_Type"": ""UnityEditor.ShaderGraph.Internal.Vector1ShaderProperty"",
    ""m_ObjectId"": ""{id}"",
    ""m_Guid"": {{ ""m_GuidSerialized"": ""{guid}"" }},
    ""promotedFromAssetID"": """",
    ""promotedFromCategoryName"": """",
    ""promotedOrdering"": -1,
    ""m_Name"": ""{name}"",
    ""m_DefaultRefNameVersion"": 1,
    ""m_RefNameGeneratedByDisplayName"": ""{name}"",
    ""m_DefaultReferenceName"": ""{refName}"",
    ""m_OverrideReferenceName"": """",
    ""m_GeneratePropertyBlock"": true,
    ""m_UseCustomSlotLabel"": false,
    ""m_CustomSlotLabel"": """",
    ""m_DismissedVersion"": 0,
    ""m_Precision"": 0,
    ""overrideHLSLDeclaration"": false,
    ""hlslDeclarationOverride"": 0,
    ""m_Hidden"": false,
    ""m_PerRendererData"": false,
    ""m_customAttributes"": [],
    ""m_Value"": {val.ToString(System.Globalization.CultureInfo.InvariantCulture)},
    ""m_FloatType"": 0,
    ""m_RangeValues"": {{ ""x"": 0.0, ""y"": 1.0 }}
}}");
    }

    static void AppendColorProperty(StringBuilder sb, string id, string name, string refName, string guid, float r, float g, float b, float a)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 3,
    ""m_Type"": ""UnityEditor.ShaderGraph.Internal.ColorShaderProperty"",
    ""m_ObjectId"": ""{id}"",
    ""m_Guid"": {{ ""m_GuidSerialized"": ""{guid}"" }},
    ""promotedFromAssetID"": """",
    ""promotedFromCategoryName"": """",
    ""promotedOrdering"": -1,
    ""m_Name"": ""{name}"",
    ""m_DefaultRefNameVersion"": 1,
    ""m_RefNameGeneratedByDisplayName"": ""{name}"",
    ""m_DefaultReferenceName"": ""{refName}"",
    ""m_OverrideReferenceName"": """",
    ""m_GeneratePropertyBlock"": true,
    ""m_UseCustomSlotLabel"": false,
    ""m_CustomSlotLabel"": """",
    ""m_DismissedVersion"": 0,
    ""m_Precision"": 0,
    ""overrideHLSLDeclaration"": false,
    ""hlslDeclarationOverride"": 0,
    ""m_Hidden"": false,
    ""m_PerRendererData"": false,
    ""m_customAttributes"": [],
    ""m_Value"": {{ ""r"": {r.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""g"": {g.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""b"": {b.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""a"": {a.ToString(System.Globalization.CultureInfo.InvariantCulture)} }},
    ""m_ColorMode"": 1
}}");
    }

    static void AppendTexture2DProperty(StringBuilder sb, string id, string name, string refName, string guid)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.Internal.Texture2DShaderProperty"",
    ""m_ObjectId"": ""{id}"",
    ""m_Guid"": {{ ""m_GuidSerialized"": ""{guid}"" }},
    ""promotedFromAssetID"": """",
    ""promotedFromCategoryName"": """",
    ""promotedOrdering"": -1,
    ""m_Name"": ""{name}"",
    ""m_DefaultRefNameVersion"": 1,
    ""m_RefNameGeneratedByDisplayName"": ""{name}"",
    ""m_DefaultReferenceName"": ""{refName}"",
    ""m_OverrideReferenceName"": """",
    ""m_GeneratePropertyBlock"": true,
    ""m_UseCustomSlotLabel"": false,
    ""m_CustomSlotLabel"": """",
    ""m_DismissedVersion"": 0,
    ""m_Precision"": 0,
    ""overrideHLSLDeclaration"": false,
    ""hlslDeclarationOverride"": 0,
    ""m_Hidden"": false,
    ""m_PerRendererData"": false,
    ""m_customAttributes"": [],
    ""m_Value"": {{ ""m_SerializedTexture"": """", ""m_Guid"": """" }},
    ""isMainTexture"": false,
    ""useTilingAndOffset"": false,
    ""useTexelSize"": true,
    ""isHDR"": false,
    ""m_Modifiable"": true,
    ""m_DefaultType"": 0
}}");
    }

    static void AppendPropertyNode(StringBuilder sb, string nodeId, string slotId, string propId, float x, float y, string name, bool isFloat)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.PropertyNode"",
    ""m_ObjectId"": ""{nodeId}"",
    ""m_Group"": {{ ""m_Id"": """" }},
    ""m_Name"": ""Property"",
    ""m_DrawState"": {{
        ""m_Expanded"": true,
        ""m_Position"": {{ ""serializedVersion"": ""2"", ""x"": {x.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""y"": {y.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""width"": 160.0, ""height"": 34.0 }}
    }},
    ""m_Slots"": [ {{ ""m_Id"": ""{slotId}"" }} ],
    ""synonyms"": [],
    ""m_Precision"": 0,
    ""m_PreviewExpanded"": true,
    ""m_DismissedVersion"": 0,
    ""m_PreviewMode"": 0,
    ""m_CustomColors"": {{ ""m_SerializableColors"": [] }},
    ""m_Property"": {{ ""m_Id"": ""{propId}"" }}
}}");

        if (isFloat)
        {
            AppendVector1Slot(sb, slotId, 0, name, 1, 0f, 0f);
        }
        else if (name == "Base Map")
        {
            sb.AppendLine();
            sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.Texture2DMaterialSlot"",
    ""m_ObjectId"": ""{slotId}"",
    ""m_Id"": 0,
    ""m_DisplayName"": ""{name}"",
    ""m_SlotType"": 1,
    ""m_Hidden"": false,
    ""m_ShaderOutputName"": ""Out"",
    ""m_StageCapability"": 3,
    ""m_BareResource"": false
}}");
        }
        else
        {
            // Color property output slot
            sb.AppendLine();
            sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.Vector4MaterialSlot"",
    ""m_ObjectId"": ""{slotId}"",
    ""m_Id"": 0,
    ""m_DisplayName"": ""{name}"",
    ""m_SlotType"": 1,
    ""m_Hidden"": false,
    ""m_ShaderOutputName"": ""Out"",
    ""m_StageCapability"": 3,
    ""m_Value"": {{ ""x"": 0.0, ""y"": 0.0, ""z"": 0.0, ""w"": 0.0 }},
    ""m_DefaultValue"": {{ ""x"": 0.0, ""y"": 0.0, ""z"": 0.0, ""w"": 0.0 }},
    ""m_Labels"": []
}}");
        }
    }

    static void AppendStepNode(StringBuilder sb, string nodeId, string edgeSlotId, string inSlotId, string outSlotId, float x, float y)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.StepNode"",
    ""m_ObjectId"": ""{nodeId}"",
    ""m_Group"": {{ ""m_Id"": """" }},
    ""m_Name"": ""Step"",
    ""m_DrawState"": {{
        ""m_Expanded"": true,
        ""m_Position"": {{ ""serializedVersion"": ""2"", ""x"": {x.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""y"": {y.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""width"": 208.0, ""height"": 302.0 }}
    }},
    ""m_Slots"": [
        {{ ""m_Id"": ""{edgeSlotId}"" }},
        {{ ""m_Id"": ""{inSlotId}"" }},
        {{ ""m_Id"": ""{outSlotId}"" }}
    ],
    ""synonyms"": [ ""step"" ],
    ""m_Precision"": 0,
    ""m_PreviewExpanded"": true,
    ""m_DismissedVersion"": 0,
    ""m_PreviewMode"": 0,
    ""m_CustomColors"": {{ ""m_SerializableColors"": [] }}
}}");
        AppendDynamicVectorSlot(sb, edgeSlotId, 0, "Edge", 0, 1f);
        AppendDynamicVectorSlot(sb, inSlotId, 1, "In", 0, 0f);
        AppendDynamicVectorSlot(sb, outSlotId, 2, "Out", 1, 0f);
    }

    static void AppendSubtractNode(StringBuilder sb, string nodeId, string aSlotId, string bSlotId, string outSlotId, float x, float y)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.SubtractNode"",
    ""m_ObjectId"": ""{nodeId}"",
    ""m_Group"": {{ ""m_Id"": """" }},
    ""m_Name"": ""Subtract"",
    ""m_DrawState"": {{
        ""m_Expanded"": true,
        ""m_Position"": {{ ""serializedVersion"": ""2"", ""x"": {x.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""y"": {y.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""width"": 208.0, ""height"": 302.0 }}
    }},
    ""m_Slots"": [
        {{ ""m_Id"": ""{aSlotId}"" }},
        {{ ""m_Id"": ""{bSlotId}"" }},
        {{ ""m_Id"": ""{outSlotId}"" }}
    ],
    ""synonyms"": [ ""subtraction"", ""minus"" ],
    ""m_Precision"": 0,
    ""m_PreviewExpanded"": true,
    ""m_DismissedVersion"": 0,
    ""m_PreviewMode"": 0,
    ""m_CustomColors"": {{ ""m_SerializableColors"": [] }}
}}");
        AppendDynamicVectorSlot(sb, aSlotId, 0, "A", 0, 1f);
        AppendDynamicVectorSlot(sb, bSlotId, 1, "B", 0, 1f);
        AppendDynamicVectorSlot(sb, outSlotId, 2, "Out", 1, 0f);
    }

    static void AppendBlockNode(StringBuilder sb, string nodeId, string slotId, string descriptor)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.BlockNode"",
    ""m_ObjectId"": ""{nodeId}"",
    ""m_Group"": {{ ""m_Id"": """" }},
    ""m_Name"": ""{descriptor}"",
    ""m_DrawState"": {{
        ""m_Expanded"": true,
        ""m_Position"": {{ ""serializedVersion"": ""2"", ""x"": 0.0, ""y"": 0.0, ""width"": 0.0, ""height"": 0.0 }}
    }},
    ""m_Slots"": [ {{ ""m_Id"": ""{slotId}"" }} ],
    ""synonyms"": [],
    ""m_Precision"": 0,
    ""m_PreviewExpanded"": true,
    ""m_DismissedVersion"": 0,
    ""m_PreviewMode"": 0,
    ""m_CustomColors"": {{ ""m_SerializableColors"": [] }},
    ""m_SerializedDescriptor"": ""{descriptor}""
}}");
    }

    // ===== Slot helpers =====

    static void AppendVector1Slot(StringBuilder sb, string id, int slotId, string name, int slotType, float val, float def)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.Vector1MaterialSlot"",
    ""m_ObjectId"": ""{id}"",
    ""m_Id"": {slotId},
    ""m_DisplayName"": ""{name}"",
    ""m_SlotType"": {slotType},
    ""m_Hidden"": false,
    ""m_ShaderOutputName"": ""{name.Replace(" ", "")}"",
    ""m_StageCapability"": 3,
    ""m_Value"": {val.ToString(System.Globalization.CultureInfo.InvariantCulture)},
    ""m_DefaultValue"": {def.ToString(System.Globalization.CultureInfo.InvariantCulture)},
    ""m_Labels"": [],
    ""m_LiteralMode"": false
}}");
    }

    static void AppendVector1SlotBlock(StringBuilder sb, string id, int slotId, string displayName, string outputName, int stageCap, float val)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.Vector1MaterialSlot"",
    ""m_ObjectId"": ""{id}"",
    ""m_Id"": {slotId},
    ""m_DisplayName"": ""{displayName}"",
    ""m_SlotType"": 0,
    ""m_Hidden"": false,
    ""m_ShaderOutputName"": ""{outputName}"",
    ""m_StageCapability"": {stageCap},
    ""m_Value"": {val.ToString(System.Globalization.CultureInfo.InvariantCulture)},
    ""m_DefaultValue"": {val.ToString(System.Globalization.CultureInfo.InvariantCulture)},
    ""m_Labels"": [],
    ""m_LiteralMode"": false
}}");
    }

    static void AppendVector4Slot(StringBuilder sb, string id, int slotId, string name, int slotType)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.Vector4MaterialSlot"",
    ""m_ObjectId"": ""{id}"",
    ""m_Id"": {slotId},
    ""m_DisplayName"": ""{name}"",
    ""m_SlotType"": {slotType},
    ""m_Hidden"": false,
    ""m_ShaderOutputName"": ""{name}"",
    ""m_StageCapability"": 2,
    ""m_Value"": {{ ""x"": 0.0, ""y"": 0.0, ""z"": 0.0, ""w"": 0.0 }},
    ""m_DefaultValue"": {{ ""x"": 0.0, ""y"": 0.0, ""z"": 0.0, ""w"": 0.0 }},
    ""m_Labels"": []
}}");
    }

    static void AppendDynamicVectorSlot(StringBuilder sb, string id, int slotId, string name, int slotType, float val)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.DynamicVectorMaterialSlot"",
    ""m_ObjectId"": ""{id}"",
    ""m_Id"": {slotId},
    ""m_DisplayName"": ""{name}"",
    ""m_SlotType"": {slotType},
    ""m_Hidden"": false,
    ""m_ShaderOutputName"": ""{name}"",
    ""m_StageCapability"": 3,
    ""m_Value"": {{ ""x"": {val.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""y"": {val.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""z"": {val.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""w"": {val.ToString(System.Globalization.CultureInfo.InvariantCulture)} }},
    ""m_DefaultValue"": {{ ""x"": 0.0, ""y"": 0.0, ""z"": 0.0, ""w"": 0.0 }}
}}");
    }

    static void AppendDynamicValueSlot(StringBuilder sb, string id, int slotId, string name, int slotType, float diagVal)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.DynamicValueMaterialSlot"",
    ""m_ObjectId"": ""{id}"",
    ""m_Id"": {slotId},
    ""m_DisplayName"": ""{name}"",
    ""m_SlotType"": {slotType},
    ""m_Hidden"": false,
    ""m_ShaderOutputName"": ""{name}"",
    ""m_StageCapability"": 3,
    ""m_Value"": {{
        ""e00"": {diagVal.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""e01"": 0.0, ""e02"": 0.0, ""e03"": 0.0,
        ""e10"": 0.0, ""e11"": {diagVal.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""e12"": 0.0, ""e13"": 0.0,
        ""e20"": 0.0, ""e21"": 0.0, ""e22"": {diagVal.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""e23"": 0.0,
        ""e30"": 0.0, ""e31"": 0.0, ""e32"": 0.0, ""e33"": {diagVal.ToString(System.Globalization.CultureInfo.InvariantCulture)}
    }},
    ""m_DefaultValue"": {{
        ""e00"": 1.0, ""e01"": 0.0, ""e02"": 0.0, ""e03"": 0.0,
        ""e10"": 0.0, ""e11"": 1.0, ""e12"": 0.0, ""e13"": 0.0,
        ""e20"": 0.0, ""e21"": 0.0, ""e22"": 1.0, ""e23"": 0.0,
        ""e30"": 0.0, ""e31"": 0.0, ""e32"": 0.0, ""e33"": 1.0
    }}
}}");
    }

    static void AppendUVSlot(StringBuilder sb, string id, int slotId, string name, int slotType)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.UVMaterialSlot"",
    ""m_ObjectId"": ""{id}"",
    ""m_Id"": {slotId},
    ""m_DisplayName"": ""{name}"",
    ""m_SlotType"": {slotType},
    ""m_Hidden"": false,
    ""m_ShaderOutputName"": ""{name}"",
    ""m_StageCapability"": 3,
    ""m_Value"": {{ ""x"": 0.0, ""y"": 0.0 }},
    ""m_DefaultValue"": {{ ""x"": 0.0, ""y"": 0.0 }},
    ""m_Labels"": [],
    ""m_Channel"": 0
}}");
    }

    static void AppendTexture2DInputSlot(StringBuilder sb, string id, int slotId, string name)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.Texture2DInputMaterialSlot"",
    ""m_ObjectId"": ""{id}"",
    ""m_Id"": {slotId},
    ""m_DisplayName"": ""{name}"",
    ""m_SlotType"": 0,
    ""m_Hidden"": false,
    ""m_ShaderOutputName"": ""{name}"",
    ""m_StageCapability"": 3,
    ""m_BareResource"": false,
    ""m_Texture"": {{ ""m_SerializedTexture"": """", ""m_Guid"": """" }},
    ""m_DefaultType"": 0
}}");
    }

    static void AppendSamplerSlot(StringBuilder sb, string id, int slotId, string name)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.SamplerStateMaterialSlot"",
    ""m_ObjectId"": ""{id}"",
    ""m_Id"": {slotId},
    ""m_DisplayName"": ""{name}"",
    ""m_SlotType"": 0,
    ""m_Hidden"": false,
    ""m_ShaderOutputName"": ""{name}"",
    ""m_StageCapability"": 3,
    ""m_BareResource"": false
}}");
    }

    static void AppendPositionSlot(StringBuilder sb, string id)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.PositionMaterialSlot"",
    ""m_ObjectId"": ""{id}"",
    ""m_Id"": 0,
    ""m_DisplayName"": ""Position"",
    ""m_SlotType"": 0,
    ""m_Hidden"": false,
    ""m_ShaderOutputName"": ""Position"",
    ""m_StageCapability"": 1,
    ""m_Value"": {{ ""x"": 0.0, ""y"": 0.0, ""z"": 0.0 }},
    ""m_DefaultValue"": {{ ""x"": 0.0, ""y"": 0.0, ""z"": 0.0 }},
    ""m_Labels"": [],
    ""m_Space"": 0
}}");
    }

    static void AppendNormalSlot(StringBuilder sb, string id, int stageCap, int space)
    {
        string displayName = space == 3 ? "Normal (Tangent Space)" : "Normal";
        string outputName = space == 3 ? "NormalTS" : "Normal";
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.NormalMaterialSlot"",
    ""m_ObjectId"": ""{id}"",
    ""m_Id"": 0,
    ""m_DisplayName"": ""{displayName}"",
    ""m_SlotType"": 0,
    ""m_Hidden"": false,
    ""m_ShaderOutputName"": ""{outputName}"",
    ""m_StageCapability"": {stageCap},
    ""m_Value"": {{ ""x"": 0.0, ""y"": 0.0, ""z"": 0.0 }},
    ""m_DefaultValue"": {{ ""x"": 0.0, ""y"": 0.0, ""z"": 0.0 }},
    ""m_Labels"": [],
    ""m_Space"": {space}
}}");
    }

    static void AppendTangentSlot(StringBuilder sb, string id)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.TangentMaterialSlot"",
    ""m_ObjectId"": ""{id}"",
    ""m_Id"": 0,
    ""m_DisplayName"": ""Tangent"",
    ""m_SlotType"": 0,
    ""m_Hidden"": false,
    ""m_ShaderOutputName"": ""Tangent"",
    ""m_StageCapability"": 1,
    ""m_Value"": {{ ""x"": 0.0, ""y"": 0.0, ""z"": 0.0 }},
    ""m_DefaultValue"": {{ ""x"": 0.0, ""y"": 0.0, ""z"": 0.0 }},
    ""m_Labels"": [],
    ""m_Space"": 0
}}");
    }

    static void AppendColorRGBSlot(StringBuilder sb, string id, int slotId, string displayName, string outputName, int stageCap, float val, int colorMode)
    {
        sb.AppendLine();
        sb.AppendLine($@"{{
    ""m_SGVersion"": 0,
    ""m_Type"": ""UnityEditor.ShaderGraph.ColorRGBMaterialSlot"",
    ""m_ObjectId"": ""{id}"",
    ""m_Id"": {slotId},
    ""m_DisplayName"": ""{displayName}"",
    ""m_SlotType"": 0,
    ""m_Hidden"": false,
    ""m_ShaderOutputName"": ""{outputName}"",
    ""m_StageCapability"": {stageCap},
    ""m_Value"": {{ ""x"": {val.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""y"": {val.ToString(System.Globalization.CultureInfo.InvariantCulture)}, ""z"": {val.ToString(System.Globalization.CultureInfo.InvariantCulture)} }},
    ""m_DefaultValue"": {{ ""x"": 0.0, ""y"": 0.0, ""z"": 0.0 }},
    ""m_Labels"": [],
    ""m_ColorMode"": {colorMode},
    ""m_DefaultColor"": {{ ""r"": 0.0, ""g"": 0.0, ""b"": 0.0, ""a"": 1.0 }}
}}");
    }
}
