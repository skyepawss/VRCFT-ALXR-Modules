using LibALXR;
using Microsoft.Extensions.Logging;

namespace ALXR
{
    /// <summary>
    /// Logs what the runtime/client actually provides, which can be less than what the config asked for.
    /// Shared by the local and remote modules, only logs on changes.
    /// </summary>
    public sealed class TrackingSourceLogger
    {
        private (ALXREyeTrackingType, ALXRFacialExpressionType)? lastSources = null;
        private bool gazePoseSeen = false;

        public void Reset()
        {
            lastSources = null;
            gazePoseSeen = false;
        }

        public void Update(ref ALXRFacialEyePacket packet, ILogger logger)
        {
            var sources = (packet.eyeTrackerType, packet.expressionType);
            if (lastSources != sources)
            {
                lastSources = sources;
                logger.LogInformation($"Active tracking sources, eye: {packet.eyeTrackerType}, face: {packet.expressionType}");
            }

            bool poseValid;
            unsafe
            {
                poseValid = packet.isEyeGazePoseValid[0] != 0 || packet.isEyeGazePoseValid[1] != 0;
            }
            if (poseValid && !gazePoseSeen)
            {
                gazePoseSeen = true;
                logger.LogInformation("Receiving valid eye gaze poses.");
            }
        }
    }
}
