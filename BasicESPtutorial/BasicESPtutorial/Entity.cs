using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace BasicESPtutorial
{
    public class Entity
    {
        public List<Vector3> bones { get; set; }
        public List<Vector2> bones2d { get; set; }
        public float distance { get; set; }
        public string name { get; set; }
        public Vector3 position { get; set; }
        public Vector3 viewOffset { get; set; }
        public Vector2 position2D { get; set; }
        public Vector2 viewPosition2D { get; set; }
        public int team { get; set; }
        public int health { get; set; }

    }
    public enum BoneIds
    {
        Waist = 1,
        Neck = 6,
        Head = 7,
        ShoulderLeft = 13,
        foreLeft = 14,
        HandLeft = 15,
        ShoulderRight = 9,
        foreRight = 10,
        HandRight = 11,
        KneeLeft = 17,
        feetLeft = 19,
        KneeRight = 20,
        feetRight = 22,
    }
}


