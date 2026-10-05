using OVRSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Valve.VR;

namespace TrackingBridge
{
    internal class VR
    {
        static Application application;


        static Utils.TrackingPose workPose = new(); //  reusing the same one to reduce garbage
        static Utils.Input workInput = new();

        //  temp
        static double x;

        public static void InitializeVR() {
            try
            {
                Console.WriteLine("Initializing SteamVR...");
                //  maybe swap to scene or other if things don't work
                application = new(Application.ApplicationType.Scene);
                Console.WriteLine("SteamVR ready!");
            }
            catch (Exception e) {
                Console.WriteLine($"SteamVR didn't start correctly.\n\n{e}\n");
                UI.AwaitInput();
                Environment.Exit(0);
            }
        }

        public static Utils.TrackingPose GetTrackingPose(Utils.DeviceType deviceType) 
        {
            //  get relevant deviceClass from deviceType
            ETrackedDeviceClass device;

            if(deviceType == Utils.DeviceType.headset)
                device = ETrackedDeviceClass.GenericTracker;
            else
                device = ETrackedDeviceClass.Controller;

            SetPose(device, deviceType);

            return workPose;
        }

        public static Utils.Input GetInput(Utils.DeviceType deviceType) 
        {
            //  TODO:
            //  replace with real OpenVR data
            return workInput;
        }

        //  no output, just sets to workPose. reduces garbage
        public static void SetPose(ETrackedDeviceClass type, Utils.DeviceType deviceType) {
            for (int i = 0; i < OpenVR.k_unMaxTrackedDeviceCount; i++)
            {
                //Console.WriteLine("Start");
                if (!application.OVRSystem.IsTrackedDeviceConnected((uint)i))
                    continue;

                var device = application.OVRSystem.GetTrackedDeviceClass((uint)i);
                if (device != type)
                    continue;

                //  filter controllers
                if (deviceType != Utils.DeviceType.headset) {
                    if (deviceType == Utils.DeviceType.leftController && i != application.OVRSystem.GetTrackedDeviceIndexForControllerRole(ETrackedControllerRole.LeftHand))
                        continue;
                    else if (deviceType == Utils.DeviceType.rightController && i != application.OVRSystem.GetTrackedDeviceIndexForControllerRole(ETrackedControllerRole.RightHand))
                        continue;
                }
                //Console.WriteLine("Classes match");

                //  gets raw pose
                TrackedDevicePose_t[] poses = new TrackedDevicePose_t[OpenVR.k_unMaxTrackedDeviceCount];
                application.OVRSystem.GetDeviceToAbsoluteTrackingPose(ETrackingUniverseOrigin.TrackingUniverseStanding, 0, poses);

                //  might cause problems?
                if (!poses[i].bPoseIsValid)
                    continue;

                var poseMatrix = poses[i].mDeviceToAbsoluteTracking;

                //  m11 flipped for coordspace conversion
                workPose.position = new Vector3(poseMatrix.m3, poseMatrix.m7, -poseMatrix.m11);
                workPose.rotation = MatrixRotation(poseMatrix);
                //Console.WriteLine("Finished!!");
            }
        }

        //  https://github.com/ValveSoftware/openvr/wiki/Matrix-Usage-Example
        //  https://github.com/ValveSoftware/openvr/blob/master/samples/unity_teleport_sample/Assets/SteamVR/Scripts/SteamVR_Utils.cs
        public static Quaternion MatrixRotation(HmdMatrix34_t poseMatrix) 
        {
            //  OpenVR is -Z forward
            //  Unity is +Z forward
            //  m2, m8, m6 & m9 are inverted to convert coordinate spaces

            //var trace = poseMatrix.m0 + poseMatrix.m5 + poseMatrix.m10;

            Quaternion q = new Quaternion();

            q.W = (float)Math.Sqrt(Math.Max(0, 1 + poseMatrix.m0 + poseMatrix.m5 + poseMatrix.m10)) / 2;
            q.X = (float)Math.Sqrt(Math.Max(0, 1 + poseMatrix.m0 - poseMatrix.m5 - poseMatrix.m10)) / 2;
            q.Y = (float)Math.Sqrt(Math.Max(0, 1 - poseMatrix.m0 + poseMatrix.m5 - poseMatrix.m10)) / 2;
            q.Z = (float)Math.Sqrt(Math.Max(0, 1 - poseMatrix.m0 - poseMatrix.m5 + poseMatrix.m10)) / 2;
            q.X = CopySign(q.X, -poseMatrix.m9 - -poseMatrix.m6);
            q.Y = CopySign(q.Y, -poseMatrix.m2 - -poseMatrix.m8);
            q.Z = CopySign(q.Z, poseMatrix.m4 - poseMatrix.m1);

            return q;

            //return Quaternion.CreateFromRotationMatrix(uMatrix);

            //  flip coordinates
            /*q.X = -q.X;
            q.Y = -q.Y;*/
            //return q;
        }


        //  SteamVR_Utils line 137
        private static float CopySign(float sizeval, float signval)
        {
            return MathF.Sign(signval) == 1 ? MathF.Abs(sizeval) : -MathF.Abs(sizeval);
        }
    }
}
