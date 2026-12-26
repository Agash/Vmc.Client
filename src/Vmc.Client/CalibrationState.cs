namespace Vmc.Client;

/// <summary>How far a performer's calibration is.</summary>
public enum CalibrationState
{
    /// <summary>Not calibrated.</summary>
    Uncalibrated = 0,

    /// <summary>Waiting for the person to stand ready.</summary>
    WaitingForCalibrating = 1,

    /// <summary>Calibrating.</summary>
    Calibrating = 2,

    /// <summary>Calibrated.</summary>
    Calibrated = 3,
}
