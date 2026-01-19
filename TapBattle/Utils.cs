using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace TapBattle
{
    public static class Utils
    {
        private static Random random = new Random();

        public static Color GetRandomBrightColor()
        {
            // Define a minimum brightness threshold (values between 0 and 1)
            const float minBrightness = 0.3f;

            Color color;
            float brightness;
            do
            {
                // Generate random RGB values
                byte r = (byte)random.Next(256);
                byte g = (byte)random.Next(256);
                byte b = (byte)random.Next(256);

                // Create a Color object
                color = new Color(r, g, b);

                // Calculate brightness (using the luminance formula)
                brightness = 0.2126f * r / 255 + 0.7152f * g / 255 + 0.0722f * b / 255;

                // Continue generating until we find a color above the minimum brightness threshold
            } while (brightness < minBrightness); // Removed the semicolon here

            return color;
        }


        public static Vector2 GetRandomStartSide(int width, int height)
        {
            // Example implementation
            // Randomly choose a side and generate a starting position
            int side = random.Next(4);
            switch (side)
            {
                case 0: // Top
                    return new Vector2(random.Next(width), 0);
                case 1: // Right
                    return new Vector2(width, random.Next(height));
                case 2: // Bottom
                    return new Vector2(random.Next(width), height);
                case 3: // Left
                    return new Vector2(0, random.Next(height));
                default:
                    throw new ArgumentException("Invalid side chosen.");
            }
        }
        public static Vector2 GetRandomStartAny2(int width, int height)
        {
            Random random = new Random();
            int x = random.Next(width);
            int y = random.Next(height);
            return new Vector2(x, y);
        }

        public static Vector2 GetRandomStartAny(int width, int height)
        {
            Random random = new Random();

            // Define the exclusion zone directly in the method
            Vector2 exclusionCenter = new Vector2(width / 2, height / 4); //avoid this center range 2x2 is the center
            float exclusionRadius = 100f; // Example radius

            Vector2 randomPoint;

            do
            {
                int x = random.Next(width);
                int y = random.Next(height);
                randomPoint = new Vector2(x, y);
            }
            while (Vector2.Distance(randomPoint, exclusionCenter) <= exclusionRadius);

            return randomPoint;
        }



        public static Color GetPlayerColor(Dictionary<string, (int currentCount, int totalDeployed, int kills, int deaths, Color color)> statsTracker, string playerName)
        {
            if (statsTracker.ContainsKey(playerName))
            {
                return statsTracker[playerName].color;
            }
            else
            {
                // Generate a new color for the player and add it to the tracker
                var color = GetRandomBrightColor();
                statsTracker[playerName] = (0, 0, 0, 0, color); // Initialize with 0 for currentCount, totalDeployed, kills, and deaths
                return color;
            }
        }

    }
}
