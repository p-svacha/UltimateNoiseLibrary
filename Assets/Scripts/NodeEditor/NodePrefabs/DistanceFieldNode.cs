using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace UltimateNoiseLibrary
{
    public class DistanceFieldNode : NodeAttributes
    {
        public override string Description => "Creates a distance field around all values that are 1.";

        [Header("Elements")]
        public TMP_InputField Input;
        public TMP_InputField FalloffFunction;

        protected override void OnInit()
        {
            Input.onValueChanged.AddListener((x) => Node.RecalculateOutput());
            FalloffFunction.onValueChanged.AddListener((x) => Node.RecalculateOutput());
        }


        public override GradientNoise GetOutput()
        {
            if (Node.Inputs[0] == null) return null;
            if (Input.text == "") return null;
            if (!float.TryParse(Input.text, out _)) return null;
            if (!int.TryParse(FalloffFunction.text, out _)) return null;

            float distance = float.Parse(Input.text);
            int falloffFunction = int.Parse(FalloffFunction.text);

            return new ModularGradientNoise(Node.Inputs, new DistanceFieldOperation(distance, (DistanceFalloff) falloffFunction));
        }
    }
}
