// File: AutoDiagPro.Core/Constants/CanIdentifiers.cs

namespace AutoDiagPro.Core.Constants;

/// <summary>
/// Common CAN identifiers for OBD-II and diagnostic protocols.
/// </summary>
public static class CanIdentifiers
{
    // ============================================
    // OBD-II Standard CAN IDs (11-bit)
    // ============================================

    /// <summary>OBD-II Functional Request (broadcast to all ECUs)</summary>
    public const uint OBD2_FUNCTIONAL_REQUEST = 0x7DF;

    /// <summary>OBD-II ECU Response Range Start</summary>
    public const uint OBD2_RESPONSE_START = 0x7E8;

    /// <summary>OBD-II ECU Response Range End</summary>
    public const uint OBD2_RESPONSE_END = 0x7EF;

    /// <summary>OBD-II Physical Request Base (ECU1 = 0x7E0)</summary>
    public const uint OBD2_PHYSICAL_REQUEST_BASE = 0x7E0;

    // ============================================
    // Common ECU Physical Addresses
    // ============================================

    /// <summary>Engine Control Module (ECM) Request</summary>
    public const uint ECM_REQUEST = 0x7E0;

    /// <summary>Engine Control Module (ECM) Response</summary>
    public const uint ECM_RESPONSE = 0x7E8;

    /// <summary>Transmission Control Module (TCM) Request</summary>
    public const uint TCM_REQUEST = 0x7E1;

    /// <summary>Transmission Control Module (TCM) Response</summary>
    public const uint TCM_RESPONSE = 0x7E9;

    /// <summary>ABS/ESP Module Request</summary>
    public const uint ABS_REQUEST = 0x7E2;

    /// <summary>ABS/ESP Module Response</summary>
    public const uint ABS_RESPONSE = 0x7EA;

    /// <summary>Airbag/SRS Module Request</summary>
    public const uint SRS_REQUEST = 0x7E3;

    /// <summary>Airbag/SRS Module Response</summary>
    public const uint SRS_RESPONSE = 0x7EB;

    // ============================================
    // Extended CAN IDs (29-bit) - ISO 15765-4
    // ============================================

    /// <summary>Extended Addressing Functional Request</summary>
    public const uint EXTENDED_FUNCTIONAL_REQUEST = 0x18DB33F1;

    /// <summary>Extended Addressing Physical Request Base</summary>
    public const uint EXTENDED_PHYSICAL_BASE = 0x18DA00F1;

    // ============================================
    // UDS Common Addressing
    // ============================================

    /// <summary>Default Tester Address</summary>
    public const byte TESTER_ADDRESS = 0xF1;

    /// <summary>Physical Addressing Mode</summary>
    public const byte ADDRESSING_PHYSICAL = 0xDA;

    /// <summary>Functional Addressing Mode</summary>
    public const byte ADDRESSING_FUNCTIONAL = 0xDB;

    // ============================================
    // Helper Methods
    // ============================================

    /// <summary>
    /// Gets the response CAN ID for a given request CAN ID.
    /// </summary>
    /// <param name="requestId">The request CAN ID.</param>
    /// <returns>The expected response CAN ID.</returns>
    public static uint GetResponseId(uint requestId)
    {
        // Standard OBD-II physical request/response mapping
        if (requestId >= 0x7E0 && requestId <= 0x7E7)
        {
            return requestId + 8; // 0x7E0 -> 0x7E8
        }

        // Functional request returns multiple responses
        if (requestId == OBD2_FUNCTIONAL_REQUEST)
        {
            return OBD2_RESPONSE_START; // First response in range
        }

        return requestId + 8; // Default mapping
    }

    /// <summary>
    /// Checks if the CAN ID is a valid OBD-II response.
    /// </summary>
    /// <param name="canId">The CAN ID to check.</param>
    /// <returns>True if it's a valid OBD-II response ID.</returns>
    public static bool IsObd2Response(uint canId)
    {
        return canId >= OBD2_RESPONSE_START && canId <= OBD2_RESPONSE_END;
    }

    /// <summary>
    /// Builds a 29-bit extended CAN ID for physical addressing.
    /// </summary>
    /// <param name="sourceAddress">Source (tester) address.</param>
    /// <param name="targetAddress">Target (ECU) address.</param>
    /// <returns>29-bit CAN ID.</returns>
    public static uint BuildExtendedPhysicalId(byte sourceAddress, byte targetAddress)
    {
        return 0x18DA0000 | ((uint)targetAddress << 8) | sourceAddress;
    }

    /// <summary>
    /// Extracts the ECU address from a standard OBD-II response CAN ID.
    /// </summary>
    /// <param name="responseId">The response CAN ID.</param>
    /// <returns>The ECU index (0-7).</returns>
    public static int GetEcuIndex(uint responseId)
    {
        if (!IsObd2Response(responseId))
        {
            return -1;
        }

        return (int)(responseId - OBD2_RESPONSE_START);
    }
}
