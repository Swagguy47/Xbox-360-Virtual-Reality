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

        //  temp
        static double x;

        public static Utils.TrackingPose GetTrackingPose(Utils.DeviceType deviceType) 
        {
            //  TODO:
            //  replace with real OpenVR data

            //  placeholder sine wave stuff for testing trackingdata packets
            if (x >= Math.PI * 2)
                x = 0;

            x += 0.01f;

            float sinY = 0;
            sinY = (float)Math.Sin(x) / 3;
            sinY = sinY + 1.5f;

            workPose.position = new(0, sinY, 0);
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
