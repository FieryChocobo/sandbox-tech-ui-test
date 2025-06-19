using System;
using UnityEngine;

namespace Features.DeathRecap.Scripts.Data.MockData
{
    public static class MockUtil
    {
       public static Color FromHex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out var color))
            {
                return color;
            }
            
            throw new ArgumentException("Not parseable: " + hex);
        }
    }
}
