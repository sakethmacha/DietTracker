using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DietTracker
{
    public static class FoodRepository
    {
        private static readonly HashSet<string> ValidMeals = new HashSet<string>(StringComparer.Ordinal)
        {
            "Breakfast",
            "Lunch",
            "Snacks",
            "Dinner"
        };

        public static bool IsValidMealType(string meal)
        {
            return !string.IsNullOrWhiteSpace(meal) && ValidMeals.Contains(meal.Trim());
        }

        public static int GetOrCreateFood(FoodSearchItem food)
        {
            if (food == null) throw new ArgumentNullException(nameof(food));

            using (var con = Db.Open())
            using (var tx = con.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    using (var find = new SqlCommand("SELECT FoodId FROM dbo.FoodItems WITH (UPDLOCK,HOLDLOCK) WHERE ApiFoodId=@ApiFoodId", con, tx))
                    {
                        find.Parameters.Add("@ApiFoodId", SqlDbType.NVarChar, 50).Value = Clamp(food.FdcId, 50);
                        object existing = find.ExecuteScalar();
                        if (existing != null)
                        {
                            using (var update = new SqlCommand(@"UPDATE dbo.FoodItems SET FoodName=@Name,
                                CaloriesPer100g=@Cal, ProteinPer100g=@Protein, CarbsPer100g=@Carbs, FatPer100g=@Fat
                                WHERE FoodId=@Id", con, tx))
                            {
                                AddFoodParams(update, food);
                                update.Parameters.Add("@Id", SqlDbType.Int).Value = Convert.ToInt32(existing);
                                update.ExecuteNonQuery();
                            }
                            tx.Commit();
                            return Convert.ToInt32(existing);
                        }
                    }

                    using (var insert = new SqlCommand(@"INSERT dbo.FoodItems
                        (ApiFoodId,FoodName,CaloriesPer100g,ProteinPer100g,CarbsPer100g,FatPer100g)
                        VALUES(@ApiFoodId,@Name,@Cal,@Protein,@Carbs,@Fat);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);", con, tx))
                    {
                        AddFoodParams(insert, food);
                        int id = Convert.ToInt32(insert.ExecuteScalar());
                        tx.Commit();
                        return id;
                    }
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        private static void AddFoodParams(SqlCommand cmd, FoodSearchItem f)
        {
            cmd.Parameters.Add("@ApiFoodId", SqlDbType.NVarChar, 50).Value = Clamp(f.FdcId, 50);
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 300).Value = Clamp(f.Description, 300);
            AddDecimalParam(cmd, "@Cal", Math.Round(f.CaloriesPer100g, 2));
            AddDecimalParam(cmd, "@Protein", Math.Round(f.ProteinPer100g, 2));
            AddDecimalParam(cmd, "@Carbs", Math.Round(f.CarbsPer100g, 2));
            AddDecimalParam(cmd, "@Fat", Math.Round(f.FatPer100g, 2));
        }

        private static void AddDecimalParam(SqlCommand cmd, string name, decimal value)
        {
            var param = cmd.Parameters.Add(name, SqlDbType.Decimal);
            param.Precision = 10;
            param.Scale = 2;
            param.Value = value;
        }

        private static string Clamp(string value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            string trimmed = value.Trim();
            return trimmed.Length <= maxLength ? trimmed : trimmed.Substring(0, maxLength);
        }

        public static long AddFoodEntry(int userId, DateTime date, string meal, FoodSearchItem food, decimal grams)
        {
            if (food == null) throw new ArgumentNullException(nameof(food));
            if (grams <= 0) throw new ArgumentOutOfRangeException(nameof(grams), "Quantity must be greater than zero.");

            string normalizedMeal = meal != null ? meal.Trim() : string.Empty;
            if (!IsValidMealType(normalizedMeal))
                throw new ArgumentException("Invalid meal type.", nameof(meal));

            using (var con = Db.Open())
            using (var tx = con.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    long mealId;
                    using (var findMeal = new SqlCommand(@"SELECT MealEntryId FROM dbo.MealEntries WITH (UPDLOCK,HOLDLOCK)
                        WHERE UserId=@UserId AND MealDate=@Date AND MealType=@Meal", con, tx))
                    {
                        findMeal.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                        findMeal.Parameters.Add("@Date", SqlDbType.Date).Value = date.Date;
                        findMeal.Parameters.Add("@Meal", SqlDbType.NVarChar, 20).Value = normalizedMeal;
                        object value = findMeal.ExecuteScalar();
                        if (value == null)
                        {
                            using (var createMeal = new SqlCommand(@"INSERT dbo.MealEntries(UserId,MealDate,MealType)
                                VALUES(@UserId,@Date,@Meal); SELECT CAST(SCOPE_IDENTITY() AS BIGINT);", con, tx))
                            {
                                createMeal.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                                createMeal.Parameters.Add("@Date", SqlDbType.Date).Value = date.Date;
                                createMeal.Parameters.Add("@Meal", SqlDbType.NVarChar, 20).Value = normalizedMeal;
                                mealId = Convert.ToInt64(createMeal.ExecuteScalar());
                            }
                        }
                        else
                        {
                            mealId = Convert.ToInt64(value);
                        }
                    }

                    int foodId = GetOrCreateFoodInTransaction(con, tx, food);
                    decimal factor = grams / 100m;

                    using (var cmd = new SqlCommand(@"INSERT dbo.FoodEntries
                        (MealEntryId,FoodId,QuantityInGrams,Calories,Protein,Carbs,Fat)
                        VALUES(@MealId,@FoodId,@Grams,@Calories,@Protein,@Carbs,@Fat);", con, tx))
                    {
                        cmd.Parameters.Add("@MealId", SqlDbType.BigInt).Value = mealId;
                        cmd.Parameters.Add("@FoodId", SqlDbType.Int).Value = foodId;
                        AddDecimalParam(cmd, "@Grams", Math.Round(grams, 2));
                        AddDecimalParam(cmd, "@Calories", Math.Round(food.CaloriesPer100g * factor, 2));
                        AddDecimalParam(cmd, "@Protein", Math.Round(food.ProteinPer100g * factor, 2));
                        AddDecimalParam(cmd, "@Carbs", Math.Round(food.CarbsPer100g * factor, 2));
                        AddDecimalParam(cmd, "@Fat", Math.Round(food.FatPer100g * factor, 2));
                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return mealId;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        private static int GetOrCreateFoodInTransaction(SqlConnection con, SqlTransaction tx, FoodSearchItem food)
        {
            using (var cmd = new SqlCommand("SELECT FoodId FROM dbo.FoodItems WITH (UPDLOCK,HOLDLOCK) WHERE ApiFoodId=@ApiFoodId", con, tx))
            {
                cmd.Parameters.Add("@ApiFoodId", SqlDbType.NVarChar, 50).Value = Clamp(food.FdcId, 50);
                object id = cmd.ExecuteScalar();
                if (id != null) return Convert.ToInt32(id);
            }
            using (var cmd = new SqlCommand(@"INSERT dbo.FoodItems
                (ApiFoodId,FoodName,CaloriesPer100g,ProteinPer100g,CarbsPer100g,FatPer100g)
                VALUES(@ApiFoodId,@Name,@Cal,@Protein,@Carbs,@Fat); SELECT CAST(SCOPE_IDENTITY() AS INT);", con, tx))
            {
                AddFoodParams(cmd, food);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
