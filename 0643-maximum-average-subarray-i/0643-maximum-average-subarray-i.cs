public class Solution {
    public double FindMaxAverage(int[] nums, int k) {
        // contiguous  subarray with length k;
        //  and with maximum average value so it can be that there are 2 or 3 subarrys and need to find average and 
        // to find maximum

        // i just need to find maximum subarray of size k

        
        int finalsum = int.MinValue, sum = 0;
        int j = 0;
        for(int i = 0; i< nums.Length; i++){
            sum += nums[i];
            if(i >= k-1){
                if(finalsum <= sum){
                    finalsum = sum;
                }
                sum -= nums[j];
                j++; 
            }

        }

       
           return (double)finalsum / k;

        }

    }
