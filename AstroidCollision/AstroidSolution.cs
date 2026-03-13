using System;
using System.Collections.Generic;
using System.Text;

namespace AstroidCollision
{
    public class AstroidSolution
    {
        public int[] AsteroidCollision(int[] asteroids)
        {
            Stack<int> nums = new Stack<int>();

            for (int i = 0; i < asteroids.Length; i++)
            {
                if (nums.Count == 0)
                {
                    nums.Push(asteroids[i]);
                    continue;
                }

                if (nums.Peek() > 0 && asteroids[i] < 0)
                {
                    while (nums.Count>0)
                    {
                        int absoluteAstroid = asteroids[i] * -1;

                        if (absoluteAstroid > nums.Peek() && nums.Count>0 && nums.Peek() > 0)
                        {
                            nums.Pop();
                            if (nums.Count == 0)
                            {
                                nums.Push(asteroids[i]);
                                break;
                            }
                        }
                        else if (absoluteAstroid == nums.Peek())
                        {
                            nums.Pop();
                            break;
                        }
                        else if (nums.Peek() < 0 )
                        {
                            nums.Push(asteroids[i]);
                            break;
                        }
                        else
                        {
                            
                            break;
                        }
                    }

                    
                    continue;
                }

                nums.Push(asteroids[i]);

            }
            int[] result = nums.ToArray();
            Array.Reverse(result);
            return result;

        }
    }
}
