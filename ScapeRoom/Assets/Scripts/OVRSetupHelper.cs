using UnityEngine;

/// <summary>
/// Simplified OVRSetupHelper to replace the original complex implementation
/// This provides minimal functionality for Oculus VR setup
/// </summary>
public static class OVRSetupHelper
{
    /// <summary>
    /// Safe method to send OVR events (simplified version)
    /// </summary>
    /// <param name="eventType">Type of event</param>
    /// <param name="version">Version string</param>
    /// <param name="context">Context string</param>
    public static void SafeSendOVREvent(string eventType, string version, string context)
    {
        // Simplified implementation - just log for debugging
        Debug.Log($"OVR Event: {eventType} - {context} (Version: {version})");
    }

    /// <summary>
    /// Safe method to check controller button state
    /// </summary>
    /// <param name="button">Button to check</param>
    /// <param name="controller">Controller to check</param>
    /// <returns>True if button is pressed</returns>
    public static bool SafeGetControllerButton(OVRInput.Button button, OVRInput.Controller controller)
    {
        try
        {
            return OVRInput.Get(button, controller);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"Error checking controller button: {e.Message}");
            return false;
        }
    }
}
