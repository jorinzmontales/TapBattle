using Microsoft.VisualBasic.Logging;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace TapBattle
{
    public class DisplayText
    {
        public delegate void DeploySoldierDelegate(string playerName, int deployNumber, int multiplier);
        public static DeploySoldierDelegate DeploySoldier; // Delegate to notify Game1

        private SpriteFont font;
        private Dictionary<string, (int currentCount, int totalDeployed, Color color)> stats;
        private List<string> logMessages = new List<string>();
        private const int MaxLogLines = 5;

        public DisplayText(SpriteFont font, Dictionary<string, (int currentCount, int totalDeployed, Color color)> stats)
        {
            this.font = font;
            this.stats = stats;
        }

        public void DisplayLog(string message)
        {
            // Check if the message starts with "#@ction"
            if (message.StartsWith("#@ction"))
            {
                // Process the message
                string[] parts = message.Split('|');
                if (parts.Length == 4)
                {
                    string playerName = parts[1];
                    if (int.TryParse(parts[2], out int deployNumber) && int.TryParse(parts[3], out int multiplier))
                    {
                        // Deploy soldiers, with null check
                        DeploySoldier?.Invoke(SClean(playerName), deployNumber * multiplier, 1);
                    }
                    else
                    {
                        // Handle invalid number format
                        logMessages.Add("Invalid number format in action message.");
                    }
                }
                else
                {
                    // Handle invalid message format
                    logMessages.Add("Invalid action message format.");
                }
            }
            else
            {
                // Add new message
                logMessages.Add(SClean(message));
            }

            // Ensure only the latest MaxLogLines messages are kept
            if (logMessages.Count > MaxLogLines)
            {
                logMessages.RemoveAt(0);
            }
        }

        public void DrawLogs(SpriteBatch spriteBatch, int viewportWidth, int viewportHeight)
        {
            int xOffset = viewportWidth - 10;
            int yOffset = viewportHeight - 20;
            foreach (var log in logMessages.AsEnumerable().Reverse())
            {
                string filteredLog = SClean(log);

                Vector2 textSize = font.MeasureString(filteredLog);
                int textX = xOffset - (int)textSize.X;

                spriteBatch.DrawString(font, filteredLog, new Vector2(textX, yOffset), Color.LightGreen);
                yOffset -= font.LineSpacing;
                //spriteBatch.DrawString(font, SClean(logMessages[i]), new Vector2(10, viewportHeight - 150 + i * 20), Color.White);
                
            }
        }
        private string SCleanX(string input)
        {
            // Create a string to store the filtered text
            string filteredText = string.Empty;

            // Iterate through each character in the text
            foreach (char c in input)
            {
                // Check if the SpriteFont contains a glyph for the character
                if (font.Characters.Contains(c))
                {
                    filteredText += c;
                }
            }

            return filteredText;
        }
        private string SClean(string input)
        {
            // Create a string to store the filtered text
            StringBuilder filteredText = new StringBuilder();

            // Iterate through each Unicode code point in the text
            foreach (int codePoint in GetUnicodeCodePoints(input))
            {
                // Check if the SpriteFont contains a glyph for the code point
                if (font.Characters.Contains((char)codePoint))
                {
                    // Append the character corresponding to the valid code point
                    filteredText.Append(Char.ConvertFromUtf32(codePoint));
                }
            }

            return filteredText.ToString();
        }

        private static IEnumerable<int> GetUnicodeCodePoints(string text)
        {
            if (!String.IsNullOrEmpty(text))
            {
                for (int i = 0; i < text.Length; i++)
                {
                    if (Char.IsLowSurrogate(text, i))
                    {
                        continue; // Skip low surrogate pairs
                    }

                    yield return Char.ConvertToUtf32(text, i);
                }
            }
        }


        public void DrawTop10(SpriteBatch spriteBatch)
        {
            var sortedStats = stats.OrderByDescending(pair => pair.Value.currentCount)
                           .ThenByDescending(pair => pair.Value.totalDeployed)
                           .Take(10);
            Vector2 position = new Vector2(10, 10);
            int rank = 1;

            foreach (var pair in sortedStats)
            {
                string playerName = pair.Key;
                var (currentCount, totalDeployed, color) = pair.Value;
                string displayText = $"{rank}. {SClean(playerName)} - {currentCount} / {totalDeployed}";

                float scale = GetScaleForRank(rank);

                spriteBatch.DrawString(font, displayText, position, color, 0, Vector2.Zero, scale, SpriteEffects.None, 0);

                position.Y += font.LineSpacing * scale;  // Adjust Y position based on the scaled font size
                rank++;
            }
        }

        private float GetScaleForRank(int rank)
        {
            // Define scale factors for each rank
            switch (rank)
            {
                case 1: return 2.0f;  // Top 1 is largest
                case 2: return 1.5f;
                case 3: return 1.4f;
                case 4: return 1.3f;
                case 5: return 1.2f;
                case 6: return 1.1f;
                case 7: return 1.0f;
                case 8: return 0.9f;
                case 9: return 0.8f;
                case 10: return 0.7f;  // Top 10 is smallest
                default: return 1.0f;
            }
        }

        public void CountAliveSoldiers(List<Soldier> soldiers)
        {
            foreach (var playerName in stats.Keys.ToList())
            {
                stats[playerName] = (soldiers.Count(s => s.playerName == playerName && s.IsAlive), stats[playerName].totalDeployed, stats[playerName].color);
            }
        }

        public void IncreaseDeployCount(string playerName, int deployNumber)
        {
            if (stats.ContainsKey(playerName))
            {
                stats[playerName] = (stats[playerName].currentCount, stats[playerName].totalDeployed + deployNumber, stats[playerName].color);
            }
            else
            {
                stats[playerName] = (0, deployNumber, Utils.GetRandomBrightColor());
            }
        }

        
    }
}
