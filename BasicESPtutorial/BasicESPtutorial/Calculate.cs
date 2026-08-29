using Swed64;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace BasicESPtutorial
{
    public class Calculate
    {
        // just copy the following code and all while work
        public static Vector2 WorldToScreen(float[] matrix, Vector3 pos, Vector2 windowSize)
        {
            // Calculate screenW (clip space w)
            float screenW = (matrix[12] * pos.X) + (matrix[13] * pos.Y) + (matrix[14] * pos.Z) + matrix[15];

            // if entity screen X and Y
            if (screenW > 0.001f) // Entity is in front of camera
            {
                // Calculate screen coordinates
                float screenX = (matrix[0] * pos.X) + (matrix[1] * pos.Y) + (matrix[2] * pos.Z) + matrix[3];
                float screenY = (matrix[4] * pos.X) + (matrix[5] * pos.Y) + (matrix[6] * pos.Z) + matrix[7];
                // Convert to screen space
                float X = (windowSize.X / 2) + (screenX / screenW) * (windowSize.X / 2);
                float Y = (windowSize.Y / 2) - (screenY / screenW) * (windowSize.Y / 2);

                // return coordinates
                return new Vector2(X, Y);
            }
            else
            {
                return new Vector2(-99, -99);
            }
        }

        public static List<Vector3> ReadBones(IntPtr boneAddress, Swed swed)
        {
            byte[] BoneBytes = swed.ReadBytes(boneAddress, 27 * 32 + 16);
            List<Vector3> bones = new List<Vector3>();
            foreach (var boneId in Enum.GetValues(typeof(BoneIds)))
            {
                float x = BitConverter.ToSingle(BoneBytes, (int)boneId * 32 + 0);
                float y = BitConverter.ToSingle(BoneBytes, (int)boneId * 32 + 4);
                float z = BitConverter.ToSingle(BoneBytes, (int)boneId * 32 + 8);
                Vector3 currentBone = new Vector3(x, y, z);
                bones.Add(currentBone);
            }
            return bones;
        }
        public static List<Vector2> ReadBones2d(List<Vector3> bones, float[] viewMatrix, Vector2 screenSize)
        {
            List<Vector2> bones2d = new List<Vector2>();
            //  we need world to screen function
            foreach (Vector3 bone in bones)
            {
                Vector2 bone2d = WorldToScreen(viewMatrix, bone, screenSize);
                bones2d.Add(bone2d);
            }
            return bones2d;
        }
    }
}
