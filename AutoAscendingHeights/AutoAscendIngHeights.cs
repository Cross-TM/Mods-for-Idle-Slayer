﻿using UnityEngine;
using UnityEngine.EventSystems;
using HarmonyLib;

using IdleSlayerMods.Common.Extensions;
using Il2Cpp;

namespace AutoAscendingHeights;

public class AutoAscendIngHeights : MonoBehaviour
{
    public static AutoAscendIngHeights Instance { get; private set; }

    // constants
    const float LeftPadX = 0.05f;
    const float RightPadX = 0.95f;
    const float PadY = 0.5f;
    const float StandingTimeToWalk = 0.25f;
    const float AirTimeToStop = 0.5f;

    // singletons
    AscendingHeightsController _ascendingCtrl;
    Divinity _higherAltitudes;
    PlayerMovement _pm;
    PlayerInventory _pi;

    Enemy _frozenSouls = Enemies.list.FrozenSouls;
    Enemy _frozenCoins = Enemies.list.FrozenCoins;


    Quest[] AscendingQuests;
    Upgrade[] UnlockNewQuests;

    // input pads
    PointerEventData _leftPad, _rightPad;

    // state
    bool _autoAscend = true;
    bool _holdingRight;
    bool _rightPressed;
    float _standingTime;
    float _airTime;

    float AscendingStartingHeight = -1;
    float MtOttoStartingHeight = -1;


    void Awake()
    {
        Instance = this;
        _ascendingCtrl = AscendingHeightsController.instance;
        _higherAltitudes = Divinities.list.HigherAltitudes;
        _pm = PlayerMovement.instance;
        _pi = PlayerInventory.instance;
    }

    void Start()
    {
        _leftPad = MakePad(LeftPadX);
        _rightPad = MakePad(RightPadX);

        if (AscendingStartingHeight == -1) AscendingStartingHeight = Maps.list.AscendingHeightsStage1.finishAtDistance;
        if (MtOttoStartingHeight == -1) MtOttoStartingHeight = Maps.list.MtOttoAscendingHeights.finishAtDistance;
    }


    void LateUpdate()
    {

        if (Input.GetKeyDown(Plugin.Config.AutoAscendingHeightsToggleKey.Value))
            ToggleAutoAscend();

        if (!GameState.IsAscendingHeights())
        {
            SetHoldingRight(false);
            _standingTime = 0f;
            _airTime = 0f;
            return;
        }

        if (_autoAscend)
        {
            Maps.list.AscendingHeightsStage1.finishAtDistance = FinishHeight;
            Maps.list.MtOttoAscendingHeights.finishAtDistance = FinishHeight;

            UpdateHoldingRight();
        }
        else
        {
            _ascendingCtrl.currentAscendingHeightsMap.finishAtDistance = AscendingStartingHeight;
            Maps.list.MtOttoAscendingHeights.finishAtDistance = MtOttoStartingHeight;
        }
    }

    float FinishHeight =>
        (_higherAltitudes.unlocked ? -975f : 25f);

    bool IsPlaying =>
        _ascendingCtrl.currentState == AscendingHeightsController.AscendingHeightsState.Playing;

    void ToggleAutoAscend()
    {
        _autoAscend = !_autoAscend;
        Plugin.Logger.Msg($"AutoAscend: {(_autoAscend ? "ON" : "OFF")}");
        if (Plugin.Config.AutoAscendingHeightsShowPopup.Value)
            Plugin.ModHelperInstance.ShowNotification(
                $"Auto Ascend {(_autoAscend ? "Enabled" : "Disabled")}",
                _autoAscend
            );
    }

    // The finish height is reached while still bouncing on platforms, so wait until the player stands still
    void UpdateHoldingRight()
    {
        var grounded = _pm.IsGrounded();
        var standing = grounded
            && IsPlaying
            && _ascendingCtrl.FinishHeightReached()
            && Mathf.Abs(_pm.rigidBody.linearVelocity.y) < 0.1f;

        _standingTime = standing ? _standingTime + Time.deltaTime : 0f;
        _airTime = grounded ? 0f : _airTime + Time.deltaTime;

        if (_standingTime >= StandingTimeToWalk)
            SetHoldingRight(true);
        else if (_airTime >= AirTimeToStop)
            SetHoldingRight(false);
    }

    void SetHoldingRight(bool holding)
    {
        if (_holdingRight == holding) return;
        _holdingRight = holding;

        // The window may have been resized since the pad was made
        if (holding)
            _rightPad.position = new Vector2(Screen.width * RightPadX, Screen.height * PadY);

        Plugin.Logger.Msg(holding ? "Walking right to the finish" : "Stopped walking right");
    }

    // JumpPanel.LateUpdate releases a press that has no real mouse button, key or touch behind it.
    // Press again after each one, until the finish line or the chest at the end takes over.
    void HoldRight()
    {
        var hold = _holdingRight
            && _autoAscend
            && GameState.IsAscendingHeights()
            && IsPlaying;

        if (hold)
        {
            JumpPanel.lastPointerEventData = _rightPad;
            JumpPanel.jumpPressed = true;
        }
        else if (_rightPressed)
        {
            JumpPanel.jumpPressed = false;
        }

        _rightPressed = hold;
    }

    [HarmonyPatch(typeof(JumpPanel), "LateUpdate")]
    public class JumpPanelPatch
    {
        [HarmonyPostfix]
        static void Postfix()
        {
            if (Instance) Instance.HoldRight();
        }
    }

    static PointerEventData MakePad(float xFrac) => new PointerEventData(EventSystem.current)
    {
        position = new Vector2(Screen.width * xFrac, Screen.height * PadY)
    };


    public void SkipSlider(BonusStartSlider slider)
    {
        if (_autoAscend && GameState.IsAscendingHeights())
        {
            if (slider == null) return;

            while (!slider.sliderReady)
            {
                Plugin.Logger.Debug("Waiting for slider to be ready...");
            }

            slider.confirmAction?.Invoke();

        }
    }

    [HarmonyPatch(typeof(BonusStartSlider), "SetRandomPuzzle")]
    public class BonusStartSliderPatch
    {
        [HarmonyPostfix]
        static void Postfix(BonusStartSlider __instance)
        {
            AutoAscendIngHeights.Instance.SkipSlider(__instance);
        }
    }

#if DEBUG
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            MapController.instance?.ChangeMap(Maps.list.AscendingHeightsStage1);
        }
    }

#endif
}