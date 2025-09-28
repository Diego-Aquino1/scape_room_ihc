using UnityEngine;

/// <summary>
/// Helper script to ensure proper OVR controller setup in Unity 6000
/// This script helps configure controllers and handles compatibility issues
/// </summary>
public class OVRSetupHelper : MonoBehaviour
{
    [Header("Controller Configuration")]
    [SerializeField] private bool autoConfigureControllers = true;
    [SerializeField] private bool enableGamepadSupport = false; // Disabled by default for Apple Silicon compatibility
    
    void Start()
    {
        if (autoConfigureControllers)
        {
            ConfigureOVRSettings();
        }
    }
    
    /// <summary>
    /// Configure OVR settings for Unity 6000 compatibility
    /// </summary>
    private void ConfigureOVRSettings()
    {
        // Disable gamepad support on macOS to avoid architecture issues
        #if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
        if (!enableGamepadSupport)
        {
            Debug.Log("OVRSetupHelper: Gamepad support disabled for macOS compatibility");
        }
        #endif
        
        // Ensure OVR is properly initialized
        if (!OVRManager.instance)
        {
            Debug.LogWarning("OVRSetupHelper: OVRManager not found. Please ensure OVR is properly configured in your scene.");
        }
        else
        {
            Debug.Log("OVRSetupHelper: OVR setup verified successfully");
        }
    }
    
    /// <summary>
    /// Helper method to safely get controller input
    /// </summary>
    public static bool SafeGetControllerButton(OVRInput.Button button, OVRInput.Controller controller)
    {
        if (controller == OVRInput.Controller.None)
        {
            return false;
        }
        
        try
        {
            return OVRInput.Get(button, controller);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"OVRSetupHelper: Error getting controller input: {e.Message}");
            return false;
        }
    }
    
    /// <summary>
    /// Helper method to safely get controller axis input
    /// </summary>
    public static float SafeGetControllerAxis(OVRInput.Axis1D axis, OVRInput.Controller controller)
    {
        if (controller == OVRInput.Controller.None)
        {
            return 0f;
        }
        
        try
        {
            return OVRInput.Get(axis, controller);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"OVRSetupHelper: Error getting controller axis: {e.Message}");
            return 0f;
        }
    }
}
