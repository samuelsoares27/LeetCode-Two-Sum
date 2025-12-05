public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        
        for(int indice = 0; indice < nums.Length; indice++)
        {
            for(int indice2 = indice + 1; indice2 < nums.Length; indice2++)
            {
                if((nums[indice] + nums[indice2]) == target){
                    return [indice, indice2];
                }
            }
        }

        return [];
    }
}