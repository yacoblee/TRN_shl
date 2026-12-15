using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace GEM2_STANDARD
{
    public enum ACKC7
    {
        [StringValue("Accepted")]
        Accepted,
        [StringValue("Permission not granted")]
        PermissionNotGranted,
        [StringValue("Length error")]
        LengthError,
        [StringValue("Matrix overflow")]
        MatrixOverflow,
        [StringValue("PPID not found")]
        PPIDNotFound,
        [StringValue("Mode unsupported")]
        UnsupportedMode,
        [StringValue("Command will be performed with completion signaled later")]
        SignaledLater,
    }

    public enum ACKC7A
    {
        OK,
        InconsistentMDLN,
        InconsistentSOFTREV,
        InvalidCCODE,
        InvalidPPARMValue,
        ErrorDescribedByERRW7
    }

    public enum ACK10
    {
        AcceptedForDisplay,
        MessageWillNotBeDisplayed,
        TerminalNotAvailable,
    }

    public enum HCACK
    {
        [StringValue("Acknowledge, command has been performed (ACK)")]
        OK = 0,
        [StringValue("Command does not exist")]
        InvalidCommand,
        [StringValue("Cannot perform now")]
        CanNotDoNow,
        [StringValue("At least one parameter is invalid")]
        ParameterError,
        [StringValue("Acknowledge, command will be performed with completion signaled later by an event (ACK)")]
        InitiatedForAsynchronousCompletion,
        [StringValue("Rejected, already in desired condition")]
        RejectedAlreadyInDesiredCondition,
        [StringValue("No such object exists")]
        InvalidObject,
    }

    public enum CPACK
    {
        Ok = 0,
        UnknownCpname,
        IllegalValueForCpval,
        IllegalFormatForCpval,
    }

    public enum ONLACK { OK = 0, Refused, AlreadyOnline }
}
