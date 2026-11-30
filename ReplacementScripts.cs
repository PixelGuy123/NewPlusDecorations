using HarmonyLib;
using MTM101BaldAPI;
using MTM101BaldAPI.Components;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace NewPlusDecorations
{
    public class ReplacementScripts
    {
        internal class PlayerClickDisabler : MonoBehaviour
        {
            // Token: 0x060000B0 RID: 176 RVA: 0x00003FA1 File Offset: 0x000021A1
            internal void AttachToClicker(PlayerClick clicker)
            {
                this.clicker = clicker;
                this.originalReach = clicker.reach;
            }

            // Token: 0x060000B1 RID: 177 RVA: 0x00003FB6 File Offset: 0x000021B6
            internal void DisableClick(bool disable)
            {
                checked
                {
                    if (disable)
                    {
                        this.disables++;
                    }
                    else
                    {
                        this.disables--;
                    }
                    if (this.disables < 0)
                    {
                        this.disables = 0;
                    }
                    this.UpdateClickState();
                }
            }

            // Token: 0x060000B2 RID: 178 RVA: 0x00003FEF File Offset: 0x000021EF
            private void UpdateClickState()
            {
                if (this.clicker)
                {
                    this.clicker.reach = (this.IsDisabled ? -1f : this.originalReach);
                }
            }

            // Token: 0x17000004 RID: 4
            // (get) Token: 0x060000B3 RID: 179 RVA: 0x0000401E File Offset: 0x0000221E
            internal bool IsDisabled
            {
                get
                {
                    return this.disables > 0;
                }
            }

            // Token: 0x0400002E RID: 46
            [SerializeField]
            private PlayerClick clicker;

            // Token: 0x0400002F RID: 47
            [SerializeField]
            private float originalReach;

            // Token: 0x04000030 RID: 48
            private int disables;
        }
        //
        // Summary:
        //     A component added to NPCs to modify some aspects from them.
        public class NPCAttributesContainer : MonoBehaviour
        {
            private float originalDistance;

            private Looker looker;

            internal List<ValueModifier> lookermods = new List<ValueModifier>();

            //
            // Summary:
            //     Checks if the modifier exists in the looker mods.
            //
            // Parameters:
            //   modifier:
            //
            // Returns:
            //     true if modifier exists inside the looker mods, otherwise false.
            public bool HasLookerMod(ValueModifier modifier)
            {
                return lookermods.Contains(modifier);
            }

            //
            // Summary:
            //     Adds a mod to the looker mods.
            //
            // Parameters:
            //   mod:
            public void AddLookerMod(ValueModifier mod)
            {
                lookermods.Add(mod);
                UpdateLooker();
            }

            //
            // Summary:
            //     Removes a mod to the looker mods.
            //
            // Parameters:
            //   mod:
            public void RemoveLookerMod(ValueModifier mod)
            {
                lookermods.Remove(mod);
                UpdateLooker();
            }

            private void UpdateLooker()
            {
                float val = originalDistance;
                lookermods.ForEach(delegate (ValueModifier x)
                {
                    val *= x.multiplier;
                    val += x.addend;
                });
                looker.distance = Mathf.Max(0f, val);
            }

            private void Awake()
            {
                Looker component = GetComponent<Looker>();
                if ((bool)component)
                {
                    looker = component;
                    originalDistance = component.distance;
                }
                else
                {
                    Debug.LogWarning("The object: " + base.name + " doesn't have a Looker component");
                }
            }
        }
        //
        // Summary:
        //     A player component that manages the Camera's FOV.
        public class CustomPlayerCameraComponent : MonoBehaviour
        {
            private GameCamera cam;

            private float defaultFov;

            private readonly List<ValueModifier> fovModifiers = new List<ValueModifier>();

            private const float minFov = 20f;

            private const float maxFov = 125f;

            private void Awake()
            {
                cam = GetComponent<GameCamera>();
                if (cam == null)
                {
                    Debug.LogError("PixelInternalAPI: Failed to apply ReplacementScripts.CustomPlayerCameraComponent into the GameCamera, the component doesn't exist");
                    Object.DestroyImmediate(base.gameObject);
                }
                else
                {
                    defaultFov = cam.camCom.fieldOfView;
                }
            }

            private void Update()
            {
                if (fovModifiers.Count == 0)
                {
                    cam.camCom.fieldOfView = defaultFov;
                    return;
                }

                float num = defaultFov;
                for (int i = 0; i < fovModifiers.Count; i = checked(i + 1))
                {
                    num += fovModifiers[i].addend;
                }

                cam.camCom.fieldOfView = Mathf.Clamp(num, 20f, 125f);
            }

            //
            // Summary:
            //     Add a fov modifier.
            //
            // Parameters:
            //   mod:
            public void AddModifier(ValueModifier mod)
            {
                fovModifiers.Add(mod);
            }

            //
            // Summary:
            //     Remove a fov modifier.
            //
            // Parameters:
            //   mod:
            public void RemoveModifier(ValueModifier mod)
            {
                fovModifiers.Remove(mod);
            }

            internal void ResetFov()
            {
                fovModifiers.Clear();
            }

            //
            // Summary:
            //     Initiates a Reverse Slide animation (basically goes from instance.addend + offset
            //     to 0).
            //
            //     smoothness define the smoothness of the animation.
            //
            //     referenceFrameRate is the frame rate used as reference (since UnityEngine.Time.deltaTime
            //     is used).
            //
            // Parameters:
            //   instance:
            //
            //   offset:
            //
            //   smoothness:
            //
            //   referenceFrameRate:
            //
            // Type parameters:
            //   T:
            //
            // Returns:
            //     A UnityEngine.Coroutine of the animation
            public Coroutine ReverseSlideFOVAnimation<T>(T instance, float offset, float smoothness = 2f, float referenceFrameRate = 30f) where T : ValueModifier
            {
                return StartCoroutine(InternalReverseSlideFOVAnimation(instance, offset, smoothness, referenceFrameRate));
            }

            private IEnumerator InternalReverseSlideFOVAnimation<T>(T instance, float offset, float smoothness = 2f, float referenceFrameRate = 30f) where T : ValueModifier
            {
                if (smoothness <= 1f)
                {
                    Debug.LogWarning("Smoothness is less than or equal to 1f");
                    yield break;
                }

                instance.addend += offset;
                bool isPositive = instance.addend >= 0f;
                if (!fovModifiers.Contains(instance))
                {
                    AddModifier(instance);
                }

                while (!instance.addend.CompareFloats(0f))
                {
                    instance.addend += (0f - instance.addend) / smoothness * referenceFrameRate * Time.deltaTime;
                    if (isPositive)
                    {
                        if (instance.addend < 0f)
                        {
                            yield break;
                        }
                    }
                    else if (instance.addend > 0f)
                    {
                        yield break;
                    }

                    yield return null;
                }

                RemoveModifier(instance);
            }

            //
            // Summary:
            //     A basic slide animation to a selected offset from the instance.addend
            //
            //     smoothness define the smoothness of the animation.
            //
            //     referenceFrameRate is the frame rate used as reference (since UnityEngine.Time.deltaTime
            //     is used).
            //
            // Parameters:
            //   instance:
            //
            //   offset:
            //
            //   smoothness:
            //
            //   referenceFrameRate:
            //
            // Type parameters:
            //   T:
            //
            // Returns:
            //     A UnityEngine.Coroutine of the animation
            public Coroutine SlideFOVAnimation<T>(T instance, float offset, float smoothness = 2f, float referenceFrameRate = 30f) where T : ValueModifier
            {
                return StartCoroutine(InternalSlideFOVAnimation(instance, offset, smoothness, referenceFrameRate));
            }

            private IEnumerator InternalSlideFOVAnimation<T>(T instance, float offset, float smoothness = 2f, float referenceFrameRate = 30f) where T : ValueModifier
            {
                if (smoothness <= 1f)
                {
                    Debug.LogWarning("Smoothness is less than or equal to 1f");
                    yield break;
                }

                float off = Mathf.Clamp(instance.addend + offset, -20f, 125f);
                bool isPositive = off <= instance.addend;
                if (!fovModifiers.Contains(instance))
                {
                    AddModifier(instance);
                }

                while (!instance.addend.CompareFloats(off))
                {
                    instance.addend += (off - instance.addend) / smoothness * referenceFrameRate * Time.deltaTime;
                    if (isPositive)
                    {
                        if (instance.addend < off)
                        {
                            yield break;
                        }
                    }
                    else if (instance.addend > off)
                    {
                        yield break;
                    }

                    yield return null;
                }

                instance.addend = off;
            }

            //
            // Summary:
            //     A slide animation that goes from instance.addend to 0.
            //
            //     smoothness define the smoothness of the animation.
            //
            //     referenceFrameRate is the frame rate used as reference (since UnityEngine.Time.deltaTime
            //     is used).
            //
            // Parameters:
            //   instance:
            //
            //   smoothness:
            //
            //   referenceFrameRate:
            //
            // Type parameters:
            //   T:
            //
            // Returns:
            //     UnityEngine.Coroutine
            public Coroutine ResetSlideFOVAnimation<T>(T instance, float smoothness = 2f, float referenceFrameRate = 30f) where T : ValueModifier
            {
                return StartCoroutine(InternalResetSlideFOVAnimation(instance, smoothness, referenceFrameRate));
            }

            private IEnumerator InternalResetSlideFOVAnimation<T>(T instance, float smoothness = 2f, float referenceFrameRate = 30f) where T : ValueModifier
            {
                if (smoothness <= 1f)
                {
                    Debug.LogWarning("Smoothness is less than or equal to 1f");
                    yield break;
                }

                bool isPositive = instance.addend >= 0f;
                if (!fovModifiers.Contains(instance))
                {
                    AddModifier(instance);
                }

                while (!instance.addend.CompareFloats(0f))
                {
                    instance.addend += (0f - instance.addend) / smoothness * referenceFrameRate * Time.deltaTime;
                    if (isPositive)
                    {
                        if (instance.addend < 0f)
                        {
                            yield break;
                        }
                    }
                    else if (instance.addend > 0f)
                    {
                        yield break;
                    }

                    yield return null;
                }

                RemoveModifier(instance);
            }

            //
            // Summary:
            //     Does a Shaking animation in the fov.
            //
            //     intensity is the how strong the shakeness is (cannot be below 0).
            //
            //     shakeCooldown is how long the shaking goes.
            //
            //     shakePerFrames is the change of FOV after x frames passed by (to give enough
            //     time for the smoothness to actually work)
            //
            //     smoothness define the smoothness of the animation.
            //
            //     referenceFrameRate is the frame rate used as reference (since UnityEngine.Time.deltaTime
            //     is used).
            //
            // Parameters:
            //   instance:
            //
            //   smoothness:
            //
            //   intensity:
            //
            //   shakeCooldown:
            //
            //   shakePerFrames:
            //
            //   referenceFrameRate:
            //
            // Type parameters:
            //   T:
            //
            // Returns:
            //     UnityEngine.Coroutine
            public Coroutine ShakeFOVAnimation<T>(T instance, float smoothness = 1f, float intensity = 1f, float shakeCooldown = 1f, int shakePerFrames = 2, float referenceFrameRate = 30f) where T : ValueModifier
            {
                return StartCoroutine(InternalShakeFOVAnimation(instance, smoothness, intensity, shakeCooldown, shakePerFrames, referenceFrameRate));
            }

            private IEnumerator InternalShakeFOVAnimation<T>(T instance, float smoothness = 1f, float intensity = 1f, float shakeCooldown = 1f, int shakePerFrames = 2, float referenceFrameRate = 30f) where T : ValueModifier
            {
                if (smoothness < 1f)
                {
                    Debug.LogWarning("Smoothness is less than 1f");
                    yield break;
                }

                if (intensity < 0f)
                {
                    Debug.LogWarning("intensity is less than 1f");
                    yield break;
                }

                if (shakeCooldown < 0f)
                {
                    Debug.LogWarning("shake cooldown is less than 1f");
                    yield break;
                }

                float offset = Random.Range(0f - intensity, intensity);
                if (!fovModifiers.Contains(instance))
                {
                    AddModifier(instance);
                }

                int frameMax = shakePerFrames;
                while (shakeCooldown > 0f)
                {
                    instance.addend += (offset - instance.addend) / smoothness * referenceFrameRate * Time.deltaTime;
                    shakeCooldown -= Time.deltaTime;
                    int num = checked(shakePerFrames - 1);
                    shakePerFrames = num;
                    if ((float)num < 0f)
                    {
                        shakePerFrames = frameMax;
                        offset = Random.Range(0f - intensity, intensity);
                    }

                    yield return null;
                }

                RemoveModifier(instance);
            }
        }
        //
        // Summary:
        //     Storage for the layers
        public static class LayerStorage
        {
            //
            // Summary:
            //     Windows Layer.
            public static readonly LayerMask windowLayer = LayerMask.NameToLayer("Window");

            //
            // Summary:
            //     Default Billboard Layer.
            public static readonly LayerMask billboardLayer = LayerMask.NameToLayer("Billboard");

            //
            // Summary:
            //     Clickable Entities Layer.
            public static readonly LayerMask iClickableLayer = LayerMask.NameToLayer("ClickableCollidableEntities");

            //
            // Summary:
            //     Ignore Raycast Layer.
            public static readonly LayerMask ignoreRaycast = LayerMask.NameToLayer("Ignore Raycast");

            //
            // Summary:
            //     Block Raycast Layer.
            public static readonly LayerMask blockRaycast = LayerMask.NameToLayer("Block Raycast");

            //
            // Summary:
            //     Entity Standard Layer.
            public static readonly LayerMask standardEntities = LayerMask.NameToLayer("StandardEntities");

            //
            // Summary:
            //     Map Layer.
            public static readonly LayerMask map = LayerMask.NameToLayer("Map");

            //
            // Summary:
            //     UI Layer.
            public static readonly LayerMask ui = LayerMask.NameToLayer("UI");

            //
            // Summary:
            //     A specific layer used by the gum for its entity collision mask.
            public static readonly LayerMask gumCollisionMask = 2113537;

            //
            // Summary:
            //     The default layer used by the entity for its collision mask.
            public static readonly LayerMask entityCollisionMask = 2113541;

            //
            // Summary:
            //     A specific layer used by the Principal's Looker component to see the npcs.
            public static readonly LayerMask principalLookerMask = 2326529;

            //
            // Summary:
            //     A constant value to indicate the width / height of a tile.
            public const float TileBaseOffset = 10f;
        }
    }
}
