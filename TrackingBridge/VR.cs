using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace TrackingBridge
{
    internal class VR
    {
        static Utils.TrackingPose workPose = new(); //  reusing the same one to reduce garbage
        static Utils.Input workInput = new();

        public static Utils.TrackingPose GetTrackingPose(Utils.DeviceType deviceType) 
        {
            //  TODO:
            //  replace with real OpenVR data
            workPose.position = new(0, 0, 0);
            workPose.rotation = new(0, 0, 0, 0);
            return workPose;
        }

        public static Utils.Input GetInput(Utils.DeviceType deviceType) 
        {
            //  TODO:
            //  replace with real OpenVR data
            return workInput;
        }
    }
}
