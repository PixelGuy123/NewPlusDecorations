using HarmonyLib;
using MTM101BaldAPI;
using MTM101BaldAPI.AssetTools;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using MTM101BaldAPI.UI;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MTM101BaldAPI.Components.Animation;

namespace NewPlusDecorations;

//
// Summary:
//     An extension class intended for the creation of components and objects that exists
//     in-game
public static class ObjectCreationExtensions
{
    internal static SodaMachine prefab;

    internal static SpriteRenderer _billboardprefab;

    internal static SpriteRenderer _nonbillboardprefab;

    //
    // Summary:
    //     Returns the bill board prefab used to create sprite billboards.
    public static SpriteRenderer BillBoardPrefab => _billboardprefab;

    //
    // Summary:
    //     Returns the non bill board prefab used to create sprite billboards.
    public static SpriteRenderer NonBillBoardPrefab => _nonbillboardprefab;

    //
    // Summary:
    //     Creates a PropagatedAudioManager component.
    //
    // Parameters:
    //   target:
    //
    //   minDistance:
    //
    //   maxDistance:
    //
    // Returns:
    //     The PropagatedAudioManager component.
    public static PropagatedAudioManager CreatePropagatedAudioManager(this GameObject target, float minDistance = 25f, float maxDistance = 50f)
    {
        PropagatedAudioManager propagatedAudioManager = target.AddComponent<PropagatedAudioManager>();
        propagatedAudioManager.minDistance = minDistance;
        propagatedAudioManager.maxDistance = maxDistance;
        return propagatedAudioManager;
    }

    //
    // Summary:
    //     Creates an AudioManager component.
    //
    // Parameters:
    //   target:
    //
    //   minDistance:
    //
    //   maxDistance:
    //
    // Returns:
    //     The AudioManager component.
    public static AudioManager CreateAudioManager(this GameObject target, float minDistance = 25f, float maxDistance = 50f)
    {
        AudioManager audioManager = target.AddComponent<AudioManager>();
        audioManager.audioDevice = target.CreateAudioSource(minDistance, maxDistance);
        return audioManager;
    }

    //
    // Summary:
    //     Turns the AudioManager into a non positional audio (like the jhonny's shop audio
    //     for example).
    //
    // Parameters:
    //   man:
    //
    // Type parameters:
    //   T:
    //
    // Returns:
    //     The AudioManager itself.
    public static T MakeAudioManagerNonPositional<T>(this T man) where T : AudioManager
    {
        man.audioDevice.spatialBlend = 0f;
        man.positional = false;
        man.audioDevice.rolloffMode = AudioRolloffMode.Logarithmic;
        return man;
    }

    //
    // Summary:
    //     Mkaes the AudioManager automatically play something upon active. This is useful
    //     for looping songs like Playtime's song for example.
    //
    // Parameters:
    //   audio:
    //
    //   loopOnStart:
    //
    //   startingAudios:
    //
    // Type parameters:
    //   T:
    //
    // Returns:
    //     The AudioManager itself.
    public static T AddStartingAudiosToAudioManager<T>(this T audio, bool loopOnStart, params SoundObject[] startingAudios) where T : AudioManager
    {
        audio.loopOnStart = loopOnStart;
        audio.soundOnStart = startingAudios;
        return audio;
    }

    //
    // Summary:
    //     Creates a basic UnityEngine.AudioSource component.
    //
    // Parameters:
    //   target:
    //
    //   minDistance:
    //
    //   maxDistance:
    //
    // Returns:
    //     The UnityEngine.AudioSource component.
    public static AudioSource CreateAudioSource(this GameObject target, float minDistance = 25f, float maxDistance = 50f)
    {
        AudioSource audioSource = target.AddComponent<AudioSource>();
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
        return audioSource;
    }

    //
    // Summary:
    //     Creates an Entity component to an object. Warning: Adding an Entity component
    //     automatically disables the object, so make sure to use this ONLY for intended
    //     prefabs.
    //
    // Parameters:
    //   target:
    //
    //   collider:
    //
    //   triggerCollider:
    //
    //   rendererBase:
    //
    // Returns:
    //     The Entity component
    public static Entity CreateEntity(this GameObject target, Collider collider, Collider triggerCollider, Transform rendererBase = null)
    {
        LayerMask layerMask = target.layer;
        Entity entity = target.AddComponent<Entity>();
        entity.SetActive(value: false);
        target.layer = layerMask;
        if (rendererBase == null)
        {
            GameObject gameObject = new GameObject("placeholderRendererBase");
            rendererBase = gameObject.transform;
            gameObject.transform.SetParent(target.transform);
            gameObject.transform.localPosition = Vector3.zero;
        }

        entity.rendererBase = rendererBase;
        entity.collider = collider;
        entity.externalActivity = target.AddComponent<ActivityModifier>();
        entity.trigger = triggerCollider;
        Rigidbody component = target.GetComponent<Rigidbody>();
        if ((bool)component)
        {
            UnityEngine.Object.Destroy(component);
        }

        target.AddStaticRigidBody();
        return entity;
    }

    //
    // Summary:
    //     Creates an Entity component to an object. Warning: Adding an Entity component
    //     automatically disables the object, so make sure to use this ONLY for intended
    //     prefabs. The default collider added is the UnityEngine.CapsuleCollider
    //
    //     If the triggerColliderRadius is less or equal to 0, the collider is disabled
    //
    //
    // Parameters:
    //   target:
    //
    //   colliderRadius:
    //
    //   triggerColliderRadius:
    //
    //   rendererBase:
    //
    // Returns:
    //     The Entity component
    public static Entity CreateEntity(this GameObject target, float colliderRadius, float triggerColliderRadius = 0f, Transform rendererBase = null)
    {
        CapsuleCollider nonTriggerCollider;
        CapsuleCollider triggerCollider;
        return target.CreateEntity(colliderRadius, triggerColliderRadius, out nonTriggerCollider, out triggerCollider, rendererBase);
    }

    //
    // Summary:
    //     Creates an Entity component to an object. Warning: Adding an Entity component
    //     automatically disables the object, so make sure to use this ONLY for intended
    //     prefabs. The default collider added is the UnityEngine.CapsuleCollider
    //
    //     If the triggerColliderRadius is less or equal to 0, the collider is disabled
    //
    //
    // Parameters:
    //   target:
    //
    //   colliderRadius:
    //
    //   triggerColliderRadius:
    //
    //   nonTriggerCollider:
    //
    //   triggerCollider:
    //
    //   rendererBase:
    //
    // Returns:
    //     The Entity component
    public static Entity CreateEntity(this GameObject target, float colliderRadius, float triggerColliderRadius, out CapsuleCollider nonTriggerCollider, out CapsuleCollider triggerCollider, Transform rendererBase = null)
    {
        CapsuleCollider capsuleCollider = target.AddComponent<CapsuleCollider>();
        capsuleCollider.radius = colliderRadius;
        nonTriggerCollider = capsuleCollider;
        CapsuleCollider capsuleCollider2 = target.AddComponent<CapsuleCollider>();
        capsuleCollider2.isTrigger = true;
        if (triggerColliderRadius <= 0f)
        {
            capsuleCollider2.enabled = false;
        }
        else
        {
            capsuleCollider2.radius = triggerColliderRadius;
        }

        triggerCollider = capsuleCollider2;
        return target.CreateEntity(capsuleCollider, capsuleCollider2, rendererBase);
    }

    //
    // Summary:
    //     Sets a collision mask for the entity (not the GameObject layer mask, it's another
    //     mask).
    //
    // Parameters:
    //   entity:
    //
    //   layer:
    //
    // Returns:
    //     The entity itself
    public static Entity SetEntityCollisionLayerMask(this Entity entity, LayerMask layer)
    {
        entity.collisionLayerMask = layer;
        return entity;
    }

    //
    // Summary:
    //     Adds a static UnityEngine.Rigidbody component to the specified UnityEngine.GameObject
    //     with predefined settings (usually for Entity or clickable hotspots objects.).
    //
    //
    // Parameters:
    //   obj:
    //     The UnityEngine.GameObject to which the UnityEngine.Rigidbody will be added.
    //
    //
    // Returns:
    //     The added UnityEngine.Rigidbody component.
    public static Rigidbody AddStaticRigidBody(this GameObject obj)
    {
        Rigidbody rigidbody = obj.AddComponent<Rigidbody>();
        rigidbody.mass = 0f;
        rigidbody.constraints = RigidbodyConstraints.FreezeAll;
        rigidbody.angularDrag = 0f;
        rigidbody.freezeRotation = true;
        rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
        rigidbody.maxDepenetrationVelocity = 10f;
        rigidbody.maxAngularVelocity = 7f;
        rigidbody.sleepThreshold = 0.005f;
        rigidbody.solverIterations = 6;
        rigidbody.solverVelocityIterations = 1;
        return rigidbody;
    }


    //
    // Summary:
    //     Creates a AnimatedSpriteRotator component for the npc.
    //
    //     The rendererIdx indicate which renderer to be used in the NPC.spriteRenderer
    //     array.
    //
    // Parameters:
    //   npc:
    //
    //   rendererIdx:
    //
    //   map:
    //
    // Type parameters:
    //   T:
    //
    // Returns:
    //     The instance of AnimatedSpriteRotator.
    [Obsolete("Use CreateAnimatedSpriteRotator(SpriteRenderer, SpriteRotationMap[]) instead.")]
    public static AnimatedSpriteRotator CreateAnimatedSpriteRotator<T>(this T npc, int rendererIdx, params SpriteRotationMap[] map) where T : NPC
    {
        return npc.spriteRenderer[rendererIdx].CreateAnimatedSpriteRotator(map);
    }

    //
    // Summary:
    //     Creates a AnimatedSpriteRotator component for the npc.
    //
    //     The default index used for the NPC.spriteRenderer is 0.
    //
    // Parameters:
    //   npc:
    //
    //   map:
    //
    // Type parameters:
    //   T:
    //
    // Returns:
    //     The instance of AnimatedSpriteRotator.
    [Obsolete("Use CreateAnimatedSpriteRotator(SpriteRenderer, SpriteRotationMap[]) instead.")]
    public static AnimatedSpriteRotator CreateAnimatedSpriteRotator<T>(this T npc, params SpriteRotationMap[] map) where T : NPC
    {
        return npc.CreateAnimatedSpriteRotator(0, map);
    }

    //
    // Summary:
    //     Creates a AnimatedSpriteRotator component for a renderer.
    //
    // Parameters:
    //   renderer:
    //     The target UnityEngine.SpriteRenderer to be animated.
    //
    //   map:
    //
    // Returns:
    //     The instance of AnimatedSpriteRotator.
    public static AnimatedSpriteRotator CreateAnimatedSpriteRotator(this SpriteRenderer renderer, params SpriteRotationMap[] map)
    {
        AnimatedSpriteRotator animatedSpriteRotator = renderer.gameObject.AddComponent<AnimatedSpriteRotator>();
        animatedSpriteRotator.renderer = renderer;
        animatedSpriteRotator.spriteMap = map;
        return animatedSpriteRotator;
    }

    //
    // Summary:
    //     Creates a UnityEngine.SpriteRenderer object with the default billboard material
    //     and a RendererContainer.
    //
    //     The sprite will have a billboard by default.
    //
    // Parameters:
    //   sprite:
    public static SpriteRenderer CreateSpriteBillboard(Sprite sprite)
    {
        return CreateSpriteBillboard(sprite, hasBillboard: true);
    }

    //
    // Summary:
    //     Creates a UnityEngine.SpriteRenderer object with the default billboard material
    //     and a RendererContainer.
    //
    //     hasBillboard defines whether the sprite has billboard or not (refer to ChalkFace
    //     sprite when he's in the board as an example).
    //
    // Parameters:
    //   sprite:
    //
    //   hasBillboard:
    //
    // Returns:
    //     A UnityEngine.SpriteRenderer instance.
    public static SpriteRenderer CreateSpriteBillboard(Sprite sprite, bool hasBillboard)
    {
        SpriteRenderer spriteRenderer = UnityEngine.Object.Instantiate(hasBillboard ? _billboardprefab : _nonbillboardprefab);
        spriteRenderer.sprite = sprite;
        if ((bool)sprite)
        {
            spriteRenderer.name = "SpriteBillboard_" + sprite.name;
        }

        spriteRenderer.gameObject.AddComponent<RendererContainer>().renderers = new Renderer[1] { spriteRenderer };
        return spriteRenderer;
    }

    //
    // Summary:
    //     Adds a "SpriteHolder" for the renderer. So you can include offset or collision
    //     to the renderer without necessarily putting in the same object.
    //
    //     holderMask is null by default (and the layer will be the billboard layer, by
    //     default). When not null, it becomes the layer of the sprite holder.
    //
    //     Note that the SpriteHolder will be the one with the RendererContainer component,
    //     removing the one from the renderer (if it exists).
    //
    //     The offset defined will only affect the y axis.
    //
    // Parameters:
    //   renderer:
    //
    //   offset:
    //
    //   holderMask:
    //
    // Returns:
    //     The renderer itself.
    [Obsolete("Use AddSpriteHolder(SpriteRenderer, out SpriteRenderer, Vector3, LayerMask?) instead.")]
    public static SpriteRenderer AddSpriteHolder(this SpriteRenderer renderer, float offset, LayerMask? holderMask = null)
    {
        return renderer.AddSpriteHolder(Vector3.up * offset, holderMask);
    }

    //
    // Summary:
    //     Adds a "SpriteHolder" for the renderer. So you can include offset or collision
    //     to the renderer without necessarily putting in the same object.
    //
    //     holderMask is null by default (and the layer will be the billboard layer, by
    //     default). When not null, it becomes the layer of the sprite holder.
    //
    //     Note that the SpriteHolder will be the one with the RendererContainer component,
    //     removing the one from the renderer (if it exists).
    //
    // Parameters:
    //   renderer:
    //
    //   offset:
    //
    //   holderMask:
    //
    // Returns:
    //     The renderer itself.
    [Obsolete("Use AddSpriteHolder(SpriteRenderer, out SpriteRenderer, Vector3, LayerMask?) instead.")]
    public static SpriteRenderer AddSpriteHolder(this SpriteRenderer renderer, Vector3 offset, LayerMask? holderMask = null)
    {
        renderer.AddSpriteHolder(out var childRenderer, offset, holderMask);
        return childRenderer;
    }

    //
    // Summary:
    //     Adds a "SpriteHolder" for the renderer. So you can include offset or collision
    //     to the renderer without necessarily putting in the same object.
    //
    //     holderMask is null by default (and the layer will be the billboard layer, by
    //     default). When not null, it becomes the layer of the sprite holder.
    //
    //     Note that the SpriteHolder will be the one with the RendererContainer component,
    //     removing the one from the renderer (if it exists).
    //
    //     The offset defined will only affect the y axis.
    //
    // Parameters:
    //   renderer:
    //
    //   childRenderer:
    //
    //   offset:
    //
    //   holderMask:
    //
    // Returns:
    //     The renderer itself.
    public static RendererContainer AddSpriteHolder(this SpriteRenderer renderer, out SpriteRenderer childRenderer, float offset, LayerMask? holderMask = null)
    {
        return renderer.AddSpriteHolder(out childRenderer, Vector3.up * offset, holderMask);
    }

    //
    // Summary:
    //     Adds a "SpriteHolder" for the renderer. So you can include offset or collision
    //     to the renderer without necessarily putting in the same object.
    //
    //     holderMask is null by default (and the layer will be the billboard layer, by
    //     default). When not null, it becomes the layer of the sprite holder.
    //
    //     Note that the SpriteHolder will be the one with the RendererContainer component,
    //     removing the one from the renderer (if it exists).
    //
    // Parameters:
    //   renderer:
    //
    //   childRenderer:
    //
    //   offset:
    //
    //   holderMask:
    //
    // Returns:
    //     The renderer itself.
    public static RendererContainer AddSpriteHolder(this SpriteRenderer renderer, out SpriteRenderer childRenderer, Vector3 offset, LayerMask? holderMask = null)
    {
        GameObject gameObject = new GameObject("SpriteBillBoardHolder_" + renderer.name, typeof(RendererContainer));
        childRenderer = renderer;
        renderer.transform.SetParent(gameObject.transform);
        renderer.transform.localPosition = offset;
        if ((bool)renderer.GetComponent<RendererContainer>())
        {
            UnityEngine.Object.Destroy(renderer.GetComponent<RendererContainer>());
        }

        gameObject.GetComponent<RendererContainer>().renderers = new Renderer[1] { renderer };
        gameObject.layer = ((!holderMask.HasValue) ? ReplacementScripts.LayerStorage.billboardLayer : holderMask.Value);
        return gameObject.GetComponent<RendererContainer>();
    }



    //
    // Summary:
    //     Creates a simple UnityEngine.Canvas.
    //
    // Returns:
    //     A UnityEngine.Canvas instance.
    public static Canvas CreateCanvas()
    {
        Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
        canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.None;
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.gameObject.layer = ReplacementScripts.LayerStorage.ui;
        CanvasScaler canvasScaler = canvas.gameObject.AddComponent<CanvasScaler>();
        canvasScaler.referenceResolution = new Vector2(480f, 360f);
        canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasScaler.referencePixelsPerUnit = 1f;
        canvas.gameObject.AddComponent<PlaneDistance>().planeDistance = 2f;
        return canvas;
    }

    //
    // Summary:
    //     Creates a TMPro.TextMeshProUGUI object.
    //
    // Parameters:
    //   color:
    //     The color of the text.
    //
    // Returns:
    //     A TMPro.TextMeshProUGUI instance.
    public static TextMeshProUGUI CreateTextMeshProUGUI(Color color)
    {
        TextMeshProUGUI obj = new GameObject("text").AddComponent<TextMeshProUGUI>();
        ((Graphic)(object)obj).color = color;
        ((Component)(object)obj).gameObject.layer = ReplacementScripts.LayerStorage.ui;
        return obj;
    }

    //
    // Summary:
    //     Creates an UnityEngine.UI.Image.
    //
    // Parameters:
    //   canvas:
    //     The UnityEngine.Canvas the image is supposed to be attached.
    //
    //   texture:
    //     The UnityEngine.Texture2D of the image.
    //
    //   coverTheEntireScreen:
    //     If true, it'll have the same parameters as the gum overlay, to cover the entire
    //     screen.
    //
    // Returns:
    //     An UnityEngine.UI.Image instance.
    public static Image CreateImage(Canvas canvas, Texture2D texture, bool coverTheEntireScreen = true)
    {
        return CreateImage(canvas, (texture != null) ? AssetLoader.SpriteFromTexture2D(texture, 1f) : null, coverTheEntireScreen);
    }

    //
    // Summary:
    //     Creates an UnityEngine.UI.Image.
    //
    // Parameters:
    //   canvas:
    //     The UnityEngine.Canvas the image is supposed to be attached.
    //
    //   sprite:
    //     The UnityEngine.Sprite of the image.
    //
    //   coverTheEntireScreen:
    //     If true, it'll have the same parameters as the gum overlay, to cover the entire
    //     screen.
    //
    // Returns:
    //     An UnityEngine.UI.Image instance.
    public static Image CreateImage(Canvas canvas, Sprite sprite, bool coverTheEntireScreen = true)
    {
        Image image = new GameObject("Image").AddComponent<Image>();
        if (sprite != null)
        {
            image.sprite = sprite;
        }

        image.transform.SetParent(canvas.transform);
        image.transform.localPosition = Vector3.zero;
        image.gameObject.layer = ReplacementScripts.LayerStorage.ui;
        if (coverTheEntireScreen)
        {
            image.rectTransform.sizeDelta = new Vector2(0f, 360f);
            image.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            image.rectTransform.anchorMax = new Vector2(1f, 0.5f);
        }

        return image;
    }

    //
    // Summary:
    //     Creates an UnityEngine.UI.Image with no texture.
    //
    // Parameters:
    //   canvas:
    //     The UnityEngine.Canvas the image is supposed to be attached.
    //
    //   coverTheEntireScreen:
    //     If true, it'll have the same parameters as the gum overlay, to cover the entire
    //     screen.
    //
    // Returns:
    //     An UnityEngine.UI.Image instance with no texture.
    public static Image CreateImage(Canvas canvas, bool coverTheEntireScreen = true)
    {
        return CreateImage(canvas, (Sprite)null, coverTheEntireScreen);
    }
}

//
// Summary:
//     Various extension methods for textures
public static class TextureExtensions
{
    //
    // Summary:
    //     Puts a secondary texture (t2) over the first texture (t)
    //
    // Parameters:
    //   t:
    //
    //   t2:
    //
    // Exceptions:
    //   T:System.ArgumentException:
    public static void OverlayTexture(this Texture2D t, Texture2D t2)
    {
        if (t.width != t2.width || t.height != t2.height)
        {
            throw new ArgumentException($"Texture width or height don't match second texture ({t.width},{t.height} not equal to {t2.width},{t2.height})");
        }

        Color[] pixels = t.GetPixels();
        Color[] pixels2 = t2.GetPixels();
        for (int i = 0; i < pixels.Length; i = checked(i + 1))
        {
            if (!(pixels2[i].a < 1f))
            {
                pixels[i] = pixels2[i];
            }
        }

        t.SetPixels(pixels);
        t.Apply();
    }

    //
    // Summary:
    //     Take a unreadable UnityEngine.Texture2D and converts into a readable one (editable
    //     one).
    //
    // Parameters:
    //   source:
    //
    // Returns:
    //     A readable UnityEngine.Texture2D
    public static Texture2D MakeReadableTexture(this Texture2D source)
    {
        RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, 24);
        Texture2D texture2D = source;
        texture2D = new Texture2D(texture2D.width, texture2D.height, texture2D.format, texture2D.mipmapCount > 1)
        {
            name = source.name
        };
        Graphics.Blit(source, temporary);
        texture2D.filterMode = source.filterMode;
        temporary.filterMode = source.filterMode;
        texture2D.ReadPixels(new Rect(0f, 0f, temporary.width, temporary.height), 0, 0);
        texture2D.Apply();
        RenderTexture.ReleaseTemporary(temporary);
        return texture2D;
    }

    //
    // Summary:
    //     Creates a UnityEngine.Texture2D with a solidColor defined.
    //
    // Parameters:
    //   width:
    //     The width of the texture.
    //
    //   height:
    //     The height of the texture.
    //
    //   solidColor:
    //     The fill up color for the texture.
    //
    // Returns:
    //     UnityEngine.Texture2D with a solidColor defined.
    //
    // Exceptions:
    //   T:System.ArgumentException:
    public static Texture2D CreateSolidTexture(int width, int height, Color solidColor)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentException($"width or height is below 1 ({width},{height})");
        }

        Texture2D texture2D = new Texture2D(width, height)
        {
            filterMode = FilterMode.Point
        };
        checked
        {
            Color[] array = new Color[width * height];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = solidColor;
            }

            texture2D.SetPixels(array);
            texture2D.Apply();
            return texture2D;
        }
    }

    //
    // Summary:
    //     Adds an outline to the tex with a outline width of 1.
    //
    // Parameters:
    //   tex:
    //     The target texture.
    //
    //   outlineColor:
    //     The color of the outline.
    //
    // Returns:
    //     The same texture but with an outline.
    //
    // Exceptions:
    //   T:System.ArgumentException:
    public static Texture2D AddTextureOutline(this Texture2D tex, Color outlineColor)
    {
        return tex.AddTextureOutline(outlineColor, 1);
    }

    //
    // Summary:
    //     Adds an outline to the tex.
    //
    // Parameters:
    //   tex:
    //     The target texture.
    //
    //   outlineColor:
    //     The color of the outline.
    //
    //   outlineWidth:
    //     The outline's width
    //
    // Returns:
    //     The same texture but with an outline.
    //
    // Exceptions:
    //   T:System.ArgumentException:
    public static Texture2D AddTextureOutline(this Texture2D tex, Color outlineColor, int outlineWidth)
    {
        if (outlineWidth <= 0)
        {
            throw new ArgumentException("The outline width is below or equal to 0");
        }

        if (outlineWidth > tex.width || outlineWidth > tex.height)
        {
            throw new ArgumentException($"The outline width is higher than the texture's width or height (Texture Width: {tex.width}; Texture Height: {tex.height}; Outline Width: {outlineWidth})");
        }

        Color[] pixels = tex.GetPixels();
        checked
        {
            for (int i = 0; i < outlineWidth; i++)
            {
                int j;
                for (j = 0; j < tex.width; j++)
                {
                    pixels[j + i * tex.width] = outlineColor;
                }

                for (; j < pixels.Length; j += tex.width)
                {
                    pixels[j - i] = outlineColor;
                }

                for (j = pixels.Length - 1; j > pixels.Length - tex.width; j--)
                {
                    pixels[j - i * tex.width] = outlineColor;
                }

                while (j > 0)
                {
                    pixels[j + i] = outlineColor;
                    j -= tex.width;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }
    }

    //
    // Summary:
    //     Creates a Cubemap from texture
    //
    // Parameters:
    //   texture:
    //
    // Returns:
    //     Cubemap from texture
    public static Cubemap CubemapFromTexture2D(Texture2D texture)
    {
        int num = texture.height / 6;
        Cubemap cubemap = new Cubemap(num, TextureFormat.ARGB32, mipChain: false);
        cubemap.SetPixels(texture.GetPixels(0, 0, num, num), CubemapFace.NegativeZ);
        cubemap.SetPixels(texture.GetPixels(0, num, num, num), CubemapFace.PositiveZ);
        checked
        {
            cubemap.SetPixels(texture.GetPixels(0, 2 * num, num, num), CubemapFace.PositiveY);
            cubemap.SetPixels(texture.GetPixels(0, 3 * num, num, num), CubemapFace.NegativeY);
            cubemap.SetPixels(texture.GetPixels(0, 4 * num, num, num), CubemapFace.NegativeX);
            cubemap.SetPixels(texture.GetPixels(0, 5 * num, num, num), CubemapFace.PositiveX);
            cubemap.Apply();
            return cubemap;
        }
    }

    //
    // Summary:
    //     Generates the default texture atlas BB+ uses for rooms.
    //
    // Parameters:
    //   ceil:
    //
    //   wall:
    //
    //   floor:
    //
    // Returns:
    //     default texture atlas BB+ uses for rooms.
    public static Texture2D GenerateTextureAtlas(Texture2D ceil, Texture2D wall, Texture2D floor)
    {
        Texture2D texture2D = new Texture2D(512, 512, TextureFormat.RGBA32, mipChain: false);
        texture2D.filterMode = FilterMode.Point;
        Color[] colorsForTileTexture = MaterialModifier.GetColorsForTileTexture(floor, 256);
        texture2D.SetPixels(0, 0, 256, 256, colorsForTileTexture);
        colorsForTileTexture = MaterialModifier.GetColorsForTileTexture(wall, 256);
        texture2D.SetPixels(256, 256, 256, 256, colorsForTileTexture);
        colorsForTileTexture = MaterialModifier.GetColorsForTileTexture(ceil, 256);
        texture2D.SetPixels(0, 256, 256, 256, colorsForTileTexture);
        texture2D.Apply();
        return texture2D;
    }

    //
    // Summary:
    //     Applies a light increase/decrease into the texture based off the given percentage.
    //
    //
    // Parameters:
    //   tex:
    //     The texture to be applied.
    //
    //   percentage:
    //     The percentage of the light which will be based off the offset between the texture's
    //     color and the maximum light/dark that can be applied. Ranging from -100 to 100.
    //     Negative values will decrease the light, positive values will increase it.
    //
    // Returns:
    //     The applied texture.
    public static Texture2D ApplyLightLevel(this Texture2D tex, float percentage)
    {
        if (percentage == 0f)
        {
            return tex;
        }

        percentage = Mathf.Clamp(percentage, -100f, 100f) / 100f;
        Color[] pixels = tex.GetPixels();
        for (int i = 0; i < pixels.Length; i = checked(i + 1))
        {
            if (percentage > 0f)
            {
                pixels[i].r += (1f - pixels[i].r) * percentage;
                pixels[i].g += (1f - pixels[i].g) * percentage;
                pixels[i].b += (1f - pixels[i].b) * percentage;
            }
            else
            {
                pixels[i].r += (-1f - pixels[i].r) * (0f - percentage);
                pixels[i].g += (-1f - pixels[i].g) * (0f - percentage);
                pixels[i].b += (-1f - pixels[i].b) * (0f - percentage);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    //
    // Summary:
    //     Converts a full sprite sheet image into separate textures.
    //
    // Parameters:
    //   horizontalTiles:
    //     The amount of sprites horizontally (beginning from the 1 index)
    //
    //   verticalTiles:
    //     The amount of sprites vertically (beginning from the 1 index)
    //
    //   pixelsPerUnit:
    //     The pixelsPerUnit used for Sprites.
    //
    //   paths:
    //     The path to the image file.
    //
    // Returns:
    //     An array of the textures inside the sheet.
    //
    // Exceptions:
    //   T:System.IO.FileNotFoundException:
    public static Sprite[] LoadSpriteSheet(int horizontalTiles, int verticalTiles, float pixelsPerUnit, params string[] paths)
    {
        return LoadSpriteSheet(horizontalTiles, verticalTiles, pixelsPerUnit, new Vector2(0.5f, 0.5f), paths);
    }

    //
    // Summary:
    //     Converts a full sprite sheet image into separate textures.
    //
    // Parameters:
    //   horizontalTiles:
    //     The amount of sprites horizontally (beginning from the 1 index)
    //
    //   verticalTiles:
    //     The amount of sprites vertically (beginning from the 1 index)
    //
    //   pixelsPerUnit:
    //     The pixelsPerUnit used for Sprites.
    //
    //   center:
    //     The center of the sprite.
    //
    //   paths:
    //     The path to the image file.
    //
    // Returns:
    //     An array of the textures inside the sheet.
    //
    // Exceptions:
    //   T:System.IO.FileNotFoundException:
    public static Sprite[] LoadSpriteSheet(int horizontalTiles, int verticalTiles, float pixelsPerUnit, Vector2 center, params string[] paths)
    {
        string text = Path.Combine(paths);
        if (!File.Exists(text))
        {
            throw new FileNotFoundException("The path to " + text + " doesn't exist.");
        }

        Texture2D tex = AssetLoader.TextureFromFile(text);
        return AssetLoader.SpritesFromSpritesheet(horizontalTiles, verticalTiles, pixelsPerUnit, center, tex);
    }

    //
    // Summary:
    //     Converts a full sprite sheet image into separate textures.
    //
    // Parameters:
    //   horizontalTiles:
    //     The amount of sprites horizontally (beginning from the 1 index)
    //
    //   verticalTiles:
    //     The amount of sprites vertically (beginning from the 1 index)
    //
    //   paths:
    //     The path to the image file.
    //
    // Returns:
    //     An array of the textures inside the sheet.
    //
    // Exceptions:
    //   T:System.IO.FileNotFoundException:
    public static Texture2D[] LoadTextureSheet(int horizontalTiles, int verticalTiles, params string[] paths)
    {
        string text = Path.Combine(paths);
        if (!File.Exists(text))
        {
            throw new FileNotFoundException("The path to " + text + " doesn't exist.");
        }

        Texture2D texture2D = AssetLoader.TextureFromFile(text);
        Color[] pixels = texture2D.GetPixels();
        int num = texture2D.width / horizontalTiles;
        int num2 = texture2D.height / verticalTiles;
        checked
        {
            Color[] array = new Color[num * num2];
            Texture2D[] array2 = new Texture2D[horizontalTiles * verticalTiles];
            int num3 = array2.Length - 1;
            for (int i = 0; i < verticalTiles; i++)
            {
                for (int num4 = horizontalTiles - 1; num4 >= 0; num4--)
                {
                    Texture2D texture2D2 = new Texture2D(num, num2, texture2D.format, mipChain: false)
                    {
                        filterMode = texture2D.filterMode
                    };
                    int num5 = num4 * num;
                    int num6 = i * num2;
                    for (int j = 0; j < num; j++)
                    {
                        for (int k = 0; k < num2; k++)
                        {
                            array[k * num + j] = pixels[(num6 + k) * texture2D.width + (num5 + j)];
                        }
                    }

                    texture2D2.SetPixels(array);
                    texture2D2.Apply();
                    array2[num3--] = texture2D2;
                }
            }

            UnityEngine.Object.Destroy(texture2D);
            return array2;
        }
    }
}
    //
    // Summary:
    //     This class provides a bunch of generic extensions that can be useful in many
    //     situations.
    public static class GenericExtensions
{
    //
    // Summary:
    //     Performs a quadratic equation. Using x as the independent value.
    //
    // Parameters:
    //   x:
    //
    //   a:
    //
    //   b:
    //
    //   c:
    //
    // Returns:
    //     Result of the Quadratic equation.
    public static float QuadraticEquation(this float x, float a, float b, float c)
    {
        return a * (x * x) + b * x + c;
    }

    //
    // Summary:
    //     Performs a linear equation. Using x as the independent value.
    //
    // Parameters:
    //   x:
    //
    //   a:
    //
    //   b:
    //
    // Returns:
    //     Result of the Linear equation.
    public static float LinearEquation(this float x, float a, float b)
    {
        return a * x + b;
    }

    //
    // Summary:
    //     Compare the equality between two floats with a value near 0 (0.01).
    //
    // Parameters:
    //   a:
    //
    //   b:
    //
    // Returns:
    //     true if both values are nearly equal, otherwise false.
    public static bool CompareFloats(this float a, float b)
    {
        return (double)Mathf.Abs(a - b) <= 0.01;
    }

    //
    // Summary:
    //     Replace a value from the list at index with replacement.
    //
    // Parameters:
    //   list:
    //
    //   index:
    //
    //   replacement:
    //
    // Type parameters:
    //   T:
    //
    // Exceptions:
    //   T:System.IndexOutOfRangeException:
    public static void ReplaceAt<T>(this IList<T> list, int index, T replacement)
    {
        list.RemoveAt(index);
        list.Insert(index, replacement);
    }

    //
    // Summary:
    //     Add all elements from a collection to the main collection.
    //
    // Parameters:
    //   coll:
    //
    //   collection:
    //
    // Type parameters:
    //   T:
    public static void AddRange<T>(this ICollection<T> coll, IEnumerable<T> collection)
    {
        collection.Do(coll.Add);
    }

    //
    // Summary:
    //     Replace an item in the list with the replacement based on a predicate.
    //
    // Parameters:
    //   list:
    //
    //   predicate:
    //
    //   replacement:
    //
    // Type parameters:
    //   T:
    //
    // Returns:
    //     true if an item was successfully replaced, otherwise false.
    public static bool Replace<T>(this IList<T> list, Predicate<T> predicate, T replacement)
    {
        for (int i = 0; i < list.Count; i = checked(i + 1))
        {
            if (predicate(list[i]))
            {
                list.ReplaceAt(i, replacement);
                return true;
            }
        }

        return false;
    }

    //
    // Summary:
    //     Replace all items in the list with the replacement based on a predicate.
    //
    // Parameters:
    //   list:
    //
    //   predicate:
    //
    //   replacement:
    //
    // Type parameters:
    //   T:
    //
    // Returns:
    //     The amount of items replaced.
    public static int ReplaceAll<T>(this IList<T> list, Predicate<T> predicate, T replacement)
    {
        int num = 0;
        checked
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (predicate(list[i]))
                {
                    list.ReplaceAt(i, replacement);
                    num++;
                }
            }

            return num;
        }
    }

    //
    // Summary:
    //     Convert all items in a sequence using a defined func.
    //
    // Parameters:
    //   sequence:
    //
    //   func:
    //
    // Type parameters:
    //   T:
    //
    //   C:
    //
    // Returns:
    //     A new collection with all items converted to type C.
    public static IEnumerable<C> ConvertAll<T, C>(this IEnumerable<T> sequence, Func<T, C> func)
    {
        foreach (T item in sequence)
        {
            yield return func(item);
        }
    }

    //
    // Summary:
    //     Does a custom action in a CodeMatcher.
    //
    // Parameters:
    //   m:
    //
    //   a:
    //
    // Returns:
    //     The m itself.
    public static CodeMatcher CustomAction(this CodeMatcher m, Action<CodeMatcher> a)
    {
        a(m);
        return m;
    }

    //
    // Summary:
    //     Calls the UnityEngine.Debug.Log(System.Object) method in all the CodeInstructions
    //     available in m. ogPos sets the index it should begin to debug (default is -1,
    //     which means all instructions).
    //
    //     Here is the following format: "Index: OpCode >> Operand"
    //
    // Parameters:
    //   m:
    //
    //   ogPos:
    //
    // Returns:
    //     The m itself.
    public static CodeMatcher DebugLogAllInstructions(this CodeMatcher m, int ogPos = -1)
    {
        if (ogPos < 0)
        {
            ogPos = m.Pos;
            m.Start();
        }

        checked
        {
            if (m.IsInvalid)
            {
                m.Advance(ogPos - m.Pos);
                return m;
            }

            Debug.Log($"{m.Pos}: {m.Opcode} >> {m.Operand}");
            m.Advance(1);
            return m.DebugLogAllInstructions(m.Pos - ogPos);
        }
    }

    //
    // Summary:
    //     Returns all childs from the transform.
    //
    // Parameters:
    //   transform:
    //
    // Returns:
    //     A list of all childs from the transform.
    public static List<Transform> AllChilds(this Transform transform)
    {
        int childCount = transform.childCount;
        if (childCount == 0)
        {
            return new List<Transform>();
        }

        List<Transform> list = new List<Transform>();
        for (int i = 0; i < childCount; i = checked(i + 1))
        {
            list.Add(transform.GetChild(i));
        }

        return list;
    }

    //
    // Summary:
    //     Returns all childs from the transform. includeDescendants if it should also include
    //     the child of the childs (in other words, everything).
    //
    // Parameters:
    //   transform:
    //
    //   includeDescendants:
    //
    // Returns:
    //     A list of all childs from the transform.
    public static List<Transform> AllChilds(this Transform transform, bool includeDescendants)
    {
        if (!includeDescendants)
        {
            return transform.AllChilds();
        }

        List<Transform> list = new List<Transform>();
        Queue<Transform> queue = new Queue<Transform>();
        queue.Enqueue(transform);
        while (queue.Count > 0)
        {
            foreach (Transform item in queue.Dequeue().AllChilds())
            {
                list.Add(item);
                queue.Enqueue(item);
            }
        }

        return list;
    }

    //
    // Summary:
    //     Instantiate an obj but maintaning the same name and put in the HideAndDontSave
    //     scene.
    //
    // Parameters:
    //   obj:
    //
    // Type parameters:
    //   T:
    //
    // Returns:
    //     An instantiated obj.
    public static T DuplicatePrefab<T>(this T obj) where T : Component
    {
        T val = UnityEngine.Object.Instantiate(obj);
        val.gameObject.ConvertToPrefab(val.gameObject.activeSelf);
        val.name = obj.name;
        return val;
    }

    //
    // Summary:
    //     Instantiate an obj but maintaning the same name and put in the DontDestroyOnLoad
    //     scene.
    //
    // Parameters:
    //   obj:
    //
    // Returns:
    //     An instantiated obj.
    public static GameObject DuplicatePrefab(this GameObject obj)
    {
        GameObject gameObject = UnityEngine.Object.Instantiate(obj);
        gameObject.ConvertToPrefab(gameObject.activeSelf);
        gameObject.name = obj.name;
        return gameObject;
    }

    //
    // Summary:
    //     Get the code instruction (i) and set in an out parameter.
    //
    // Parameters:
    //   m:
    //
    //   i:
    //
    // Returns:
    //     The m itself.
    public static CodeMatcher GetCodeInstruction(this CodeMatcher m, out CodeInstruction i)
    {
        i = m.Instruction;
        return m;
    }

    //
    // Summary:
    //     Find a resource object by the name.
    //
    // Parameters:
    //   name:
    //
    // Type parameters:
    //   T:
    //
    // Returns:
    //     The first resource object that has the passed name.
    //
    // Exceptions:
    //   T:System.NullReferenceException:
    public static T FindResourceObjectByName<T>(string name) where T : UnityEngine.Object
    {
        return FindResourceObjects<T>().First((T x) => x.name == name);
    }

    //
    // Summary:
    //     Get the first resource object of type T.
    //
    // Type parameters:
    //   T:
    //
    // Returns:
    //     The first resource object of type T.
    //
    // Exceptions:
    //   T:System.NullReferenceException:
    public static T FindResourceObject<T>() where T : UnityEngine.Object
    {
        return Resources.FindObjectsOfTypeAll<T>().First((T x) => x.GetInstanceID() > 0);
    }

    //
    // Summary:
    //     Find all resource objects of type T.
    //
    // Type parameters:
    //   T:
    //
    // Returns:
    //     All resource objects of type T.
    //
    // Exceptions:
    //   T:System.NullReferenceException:
    public static T[] FindResourceObjects<T>() where T : UnityEngine.Object
    {
        return (from x in Resources.FindObjectsOfTypeAll<T>()
                where x.GetInstanceID() > 0
                select x).ToArray();
    }

    //
    // Summary:
    //     Inserts an If block (of single condition) into the IL Instructions.
    //
    //     ifOpcode is the opcode that defines the condition check.
    //
    //     instructions are the instructions to be done inside the if block.
    //
    //     parameters are the parameters passed for the condition check.
    //
    // Parameters:
    //   m:
    //
    //   parameters:
    //
    //   ifOpcode:
    //
    //   instructions:
    //
    // Returns:
    //     The m itself.
    //
    // Exceptions:
    //   T:System.ArgumentException:
    public static CodeMatcher InsertAnIfBlock(this CodeMatcher m, CodeInstruction[] parameters, OpCode ifOpcode, params CodeInstruction[] instructions)
    {
        return m.Insert(instructions).InsertAndAdvance(parameters).InsertBranch(ifOpcode, checked(m.Pos + instructions.Length + 1));
    }

    //
    // Summary:
    //     Inserts an If block (of single condition) into the IL Instructions and advance.
    //
    //
    //     ifOpcode is the opcode that defines the condition check.
    //
    //     instructions are the instructions to be done inside the if block.
    //
    //     parameters are the parameters passed for the condition check.
    //
    // Parameters:
    //   m:
    //
    //   parameters:
    //
    //   ifOpcode:
    //
    //   instructions:
    //
    // Returns:
    //     The m itself.
    //
    // Exceptions:
    //   T:System.ArgumentException:
    public static CodeMatcher InsertAnIfBlockAndAdvance(this CodeMatcher m, CodeInstruction[] parameters, OpCode ifOpcode, params CodeInstruction[] instructions)
    {
        return m.Insert(instructions).InsertAndAdvance(parameters).InsertBranch(ifOpcode, checked(m.Pos + instructions.Length + 1))
            .Advance(instructions.Length);
    }

    //
    // Summary:
    //     Advances to a specified index (pos);
    //
    // Parameters:
    //   m:
    //
    //   pos:
    //
    // Returns:
    //     The m itself.
    //
    // Exceptions:
    //   T:System.IndexOutOfRangeException:
    public static CodeMatcher GoTo(this CodeMatcher m, int pos)
    {
        return m.Advance(checked(pos - m.Pos));
    }

    //
    // Summary:
    //     Return the amount of empty slots in the inventory (excluding locked slots).
    //
    // Parameters:
    //   man:
    //
    // Returns:
    //     The amount of empty slots in the inventory.
    public static int SlotsAvailable(this ItemManager man)
    {
        int num = 0;
        checked
        {
            for (int i = 0; i <= man.maxItem; i++)
            {
                if (man.items[i].itemType == Items.None && !man.slotLocked[i])
                {
                    num++;
                }
            }

            return num;
        }
    }

    //
    // Summary:
    //     Tells if the slot from man at idx is locked or not.
    //
    // Parameters:
    //   man:
    //
    //   idx:
    //
    // Returns:
    //     If true, the slot is locked, otherwise false.
    public static bool IsSlotLocked(this ItemManager man, int idx)
    {
        return man.slotLocked[idx];
    }

    //
    // Summary:
    //     A simple method to set the field bypassRotation from the AnimatedSpriteRotator.
    //
    //
    //     If bypass is true. The AnimatedSpriteRotator will begin using the AnimatedSpriteRotator.targetSprite
    //     instead of the map.
    //
    // Parameters:
    //   rotator:
    //
    //   bypass:
    public static void BypassRotation(this AnimatedSpriteRotator rotator, bool bypass)
    {
        rotator.bypassRotation = bypass;
    }

    //
    // Summary:
    //     Creates an instance of SpriteRotationMap.
    //
    // Parameters:
    //   angleCount:
    //
    //   sprites:
    //
    // Returns:
    //     An instance of SpriteRotationMap.
    public static SpriteRotationMap CreateRotationMap(int angleCount, params Sprite[] sprites)
    {
        return new SpriteRotationMap
        {
            angleCount = angleCount,
            spriteSheet = sprites
        };
    }

    //
    // Summary:
    //     Adds a room function directly into the asset.
    //
    // Parameters:
    //   asset:
    //     The RoomAsset to contain the T
    //
    // Type parameters:
    //   T:
    //     The RoomFunction to be added into the asset.
    [Obsolete("Use AddRoomFunctionToContainer instead")]
    public static void AddRoomFunction<T>(this RoomAsset asset) where T : RoomFunction
    {
        asset.AddRoomFunctionToContainer<T>();
    }

    //
    // Summary:
    //     Adds a room function directly into the asset.
    //
    // Parameters:
    //   asset:
    //     The RoomAsset to contain the T
    //
    // Type parameters:
    //   T:
    //     The RoomFunction to be added into the asset.
    public static T AddRoomFunctionToContainer<T>(this RoomAsset asset) where T : RoomFunction
    {
        T val = asset.roomFunctionContainer.GetComponent<T>();
        if (!val)
        {
            val = asset.roomFunctionContainer.gameObject.AddComponent<T>();
            asset.roomFunctionContainer.AddFunction(val);
        }

        return val;
    }

    //
    // Summary:
    //     Adds an existing T object into the asset.
    //
    // Parameters:
    //   asset:
    //     The target RoomAsset.
    //
    //   func:
    //     The T object to be added.
    //
    // Type parameters:
    //   T:
    //     The type of the RoomFunction.
    public static void AddRoomFunction<T>(this RoomAsset asset, T func) where T : RoomFunction
    {
        asset.roomFunctionContainer.AddFunction(func);
    }

    //
    // Summary:
    //     Returns the PixelInternalAPI.Components.NPCAttributesContainer from the npc.
    //
    //
    // Parameters:
    //   npc:
    //     The npc.
    //
    // Returns:
    //     The PixelInternalAPI.Components.NPCAttributesContainer component.
    public static ReplacementScripts.NPCAttributesContainer GetNPCContainer(this NPC npc)
    {
        return npc.GetComponent<ReplacementScripts.NPCAttributesContainer>();
    }

    //
    // Summary:
    //     Gets the PixelInternalAPI.Components.ReplacementScripts.CustomPlayerCameraComponent through the
    //     cam.
    //
    // Parameters:
    //   cam:
    //     The GameCamera.
    //
    // Returns:
    //     The PixelInternalAPI.Components.ReplacementScripts.CustomPlayerCameraComponent component.
    public static ReplacementScripts.CustomPlayerCameraComponent GetCustomCam(this GameCamera cam)
    {
        return cam.GetComponent<ReplacementScripts.CustomPlayerCameraComponent>();
    }

    //
    // Summary:
    //     Gets the PixelInternalAPI.Components.ReplacementScripts.CustomPlayerCameraComponent through the
    //     pm.
    //
    // Parameters:
    //   pm:
    //     The PlayerManager itself.
    //
    // Returns:
    //     The PixelInternalAPI.Components.ReplacementScripts.CustomPlayerCameraComponent component.
    public static ReplacementScripts.CustomPlayerCameraComponent GetCustomCam(this PlayerManager pm)
    {
        return Singleton<CoreGameManager>.Instance.GetCamera(pm.playerNumber).GetCustomCam();
    }

    //
    // Summary:
    //     Tells whether the click abilitity from the player must be disabled or not.
    //
    // Parameters:
    //   pm:
    //     The PlayerManager targetted.
    //
    //   disable:
    //     If True, the PlayerClick will stop trying to check for IClickable`1.
    public static void DisableClick(this PlayerManager pm, bool disable)
    {
        pm.GetComponent<ReplacementScripts.PlayerClickDisabler>().DisableClick(disable);
    }
}