using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using StarterAssets;

public class DebugControls : MonoBehaviour
{
    [SerializeField] private PlayerInput playerInput;

    [SerializeField] private int startFpsCap = 60;
    [SerializeField] private float flySpeed = 6f;
    [SerializeField] private float lookSensitivity = 0.1f;

    private float gameSpeed = 1f;
    private bool paused;
    private bool showInfo = true;
    private int fpsCap;
    private float fps;

    private Camera mainCam;
    private Camera spectatorCam;
    private float yaw, pitch;

    private bool Spectating => spectatorCam != null;

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        QualitySettings.vSyncCount = 0;   // VSync would override the cap
        SetFpsCap(startFpsCap);
        mainCam = Camera.main;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.backquoteKey.wasPressedThisFrame)
        {
            Restart();
            return;
        }

        if (kb.equalsKey.wasPressedThisFrame || kb.numpadPlusKey.wasPressedThisFrame)
            gameSpeed = Mathf.Min(gameSpeed * 2f, 8f);

        if (kb.minusKey.wasPressedThisFrame || kb.numpadMinusKey.wasPressedThisFrame)
            gameSpeed = 1f;

        if (kb.leftBracketKey.wasPressedThisFrame) SetFpsCap(fpsCap - 30);
        if (kb.rightBracketKey.wasPressedThisFrame) SetFpsCap(fpsCap + 30);

        if (kb.pKey.wasPressedThisFrame)
        {
            paused = !paused;
            AudioListener.pause = paused;
            UpdatePlayerInput();
        }

        if (kb.tabKey.wasPressedThisFrame) ToggleSpectator();
        if (kb.f1Key.wasPressedThisFrame) showInfo = !showInfo;

        Time.timeScale = paused ? 0f : gameSpeed;

        if (Spectating) Fly(kb);

        if (Time.unscaledDeltaTime > 0f)
            fps = Mathf.Lerp(fps, 1f / Time.unscaledDeltaTime, 0.05f);
    }

    void SetFpsCap(int value)
    {
        fpsCap = Mathf.Clamp(value, 30, 240);
        Application.targetFrameRate = fpsCap;
    }

    void ToggleSpectator()
    {
        if (Spectating)
        {
            Destroy(spectatorCam.gameObject);
            spectatorCam = null;
            mainCam.enabled = true;
        }
        else
        {
            spectatorCam = new GameObject("SpectatorCam").AddComponent<Camera>();
            spectatorCam.CopyFrom(mainCam);
            mainCam.enabled = false;

            Vector3 angles = mainCam.transform.eulerAngles;
            yaw = angles.y;
            pitch = Mathf.DeltaAngle(0f, angles.x);
        }
        UpdatePlayerInput();
    }

    void UpdatePlayerInput()
    {
        if (playerInput == null) return;

        if (paused || Spectating)
        {
            playerInput.DeactivateInput();

            // stop the character carrying on with the last input
            var inputs = playerInput.GetComponent<StarterAssetsInputs>();
            inputs.move = Vector2.zero;
            inputs.look = Vector2.zero;
            inputs.jump = false;
            inputs.sprint = false;
        }
        else
        {
            playerInput.ActivateInput();
        }
    }

    void Fly(Keyboard kb)
    {
        Transform cam = spectatorCam.transform;

        if (Mouse.current != null && Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            yaw += delta.x * lookSensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * lookSensitivity, -89f, 89f);
        }
        cam.rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 dir = Vector3.zero;
        if (kb.wKey.isPressed) dir += cam.forward;
        if (kb.sKey.isPressed) dir -= cam.forward;
        if (kb.dKey.isPressed) dir += cam.right;
        if (kb.aKey.isPressed) dir -= cam.right;
        if (kb.eKey.isPressed) dir += Vector3.up;
        if (kb.qKey.isPressed) dir -= Vector3.up;

        float speed = kb.leftShiftKey.isPressed ? flySpeed * 3f : flySpeed;

        // unscaled, so you can still fly while paused
        cam.position += dir.normalized * speed * Time.unscaledDeltaTime;
    }

    void Restart()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnGUI()
    {
        if (!showInfo) return;

        GUI.Label(new Rect(0, 0, 600, 25),
            $"FPS {fps:0} (cap {fpsCap}) | Speed {gameSpeed}x" +
            (Spectating ? " | Free move" : ""));
    }
}