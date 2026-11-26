using Intersect.Enums;
using Intersect.Server.Core;
using Intersect.Server.Entities;
using Intersect.Server.Localization;
using Intersect.Utilities;
using NCalc;
using Newtonsoft.Json;

namespace Intersect.Server.General;

public partial class Formulas
{
    private const string DefaultFormulaMagicDamage = "Random((BaseDamage + (ScalingStat * ScaleFactor)) * CritMultiplier * .975, (BaseDamage + (ScalingStat * ScaleFactor)) * CritMultiplier * 1.025) * (100 / (100 + V_Intelligence))";
    private const string DefaultFormulaPhysicalDamage = "Random((BaseDamage + (ScalingStat * ScaleFactor)) * CritMultiplier * .975, (BaseDamage + (ScalingStat * ScaleFactor)) * CritMultiplier * 1.025) * (100 / (100 + V_Strength))";
    private const string DefaultFormulaTrueDamage = "Random((BaseDamage + (ScalingStat * ScaleFactor)) * CritMultiplier * .975, (BaseDamage + (ScalingStat * ScaleFactor)) * CritMultiplier * 1.025)";

    private static readonly string FormulasFile = Path.Combine(ServerContext.ResourceDirectory, "formulas.json");
    private static Formulas? _formulas;

    public Formula ExpFormula = new("BaseExp * Power(Gain, Level)");

    public string MagicDamage = DefaultFormulaMagicDamage;
    public string PhysicalDamage = DefaultFormulaPhysicalDamage;
    public string TrueDamage = DefaultFormulaTrueDamage;

    public static void LoadFormulas()
    {
        Console.WriteLine("Loading formulae...");

        try
        {
            _formulas = new Formulas();
            if (File.Exists(FormulasFile))
            {
                _formulas = JsonConvert.DeserializeObject<Formulas>(File.ReadAllText(FormulasFile)) ?? _formulas;
            }

            File.WriteAllText(FormulasFile, JsonConvert.SerializeObject(_formulas, Formatting.Indented));

            Expression.CacheEnabled = false;
        }
        catch (Exception ex)
        {
            throw new Exception(Strings.Formulas.Missing, ex);
        }
    }

    public static long CalculateDamage(
        long baseDamage,
        DamageType damageType,
        Stat scalingStat,
        int scaling,
        double critMultiplier,
        Entity attacker,
        Entity victim
    )
    {
        if (_formulas == null)
        {
            throw new InvalidOperationException("Formulas not yet initialized");
        }

        ArgumentNullException.ThrowIfNull(attacker, nameof(attacker));
        ArgumentNullException.ThrowIfNull(victim);

        if (attacker.Stat == null)
        {
            throw new ArgumentException(
                $@"{nameof(attacker)}.{nameof(attacker.Stat)} is null",
                nameof(attacker)
            );
        }

        if (victim.Stat == null)
        {
            throw new ArgumentException($@"{nameof(victim)}.{nameof(victim.Stat)} is null", nameof(victim));
        }

        var expressionString = damageType switch
        {
            DamageType.Physical => _formulas.PhysicalDamage,
            DamageType.Magic => _formulas.MagicDamage,
            DamageType.True => _formulas.TrueDamage,
            _ => _formulas.TrueDamage,
        };

        var expression = new Expression(expressionString);
        var negate = false;

        if (baseDamage < 0)
        {
            baseDamage = Math.Abs(baseDamage);
            negate = true;
        }

        if (expression.Parameters == null)
        {
            throw new ArgumentNullException(nameof(expression.Parameters));
        }

        try
        {
            expression.Parameters["BaseDamage"] = baseDamage;
            expression.Parameters["ScalingStat"] = attacker.Stat[(int)scalingStat].Value();
            expression.Parameters["ScaleFactor"] = scaling / 100f;
            expression.Parameters["CritMultiplier"] = critMultiplier;

            expression.Parameters["A_Strength"] = attacker.Stat[(int)Stat.Strength].Value();
            expression.Parameters["A_Dexterity"] = attacker.Stat[(int)Stat.Dexterity].Value();
            expression.Parameters["A_Intelligence"] = attacker.Stat[(int)Stat.Intelligence].Value();
            expression.Parameters["A_Stamina"] = attacker.Stat[(int)Stat.Stamina].Value();
            expression.Parameters["A_Spirit"] = attacker.Stat[(int)Stat.Spirit].Value();
            expression.Parameters["A_Luck"] = attacker.Stat[(int)Stat.Luck].Value();
            expression.Parameters["A_Level"] = attacker.Level;

            expression.Parameters["V_Strength"] = victim.Stat[(int)Stat.Strength].Value();
            expression.Parameters["V_Dexterity"] = victim.Stat[(int)Stat.Dexterity].Value();
            expression.Parameters["V_Intelligence"] = victim.Stat[(int)Stat.Intelligence].Value();
            expression.Parameters["V_Stamina"] = victim.Stat[(int)Stat.Stamina].Value();
            expression.Parameters["V_Spirit"] = victim.Stat[(int)Stat.Spirit].Value();
            expression.Parameters["V_Luck"] = victim.Stat[(int)Stat.Luck].Value();
            expression.Parameters["V_Level"] = victim.Level;

            expression.EvaluateFunction += delegate (string name, FunctionArgs args)
            {
                ArgumentNullException.ThrowIfNull(args);

                if (name == "Random")
                {
                    args.Result = Random(args);
                }
            };

            var result = Convert.ToDouble(expression.Evaluate());
            if (negate)
            {
                result = -result;
            }

            return (long)Math.Round(result);
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to evaluate damage formula", ex);
        }
    }

    private static int Random(FunctionArgs args)
    {
        if (args.Parameters == null)
        {
            throw new ArgumentNullException(nameof(args.Parameters));
        }

        var parameters = args.EvaluateParameters() ??
                         throw new NullReferenceException($"{nameof(args.EvaluateParameters)}() returned null.");

        if (parameters.Length < 2)
        {
            throw new ArgumentException($"{nameof(Random)}() requires 2 numerical parameters.");
        }

        var min = (int)Math.Round(
            (double)(parameters[0] ?? throw new NullReferenceException("First parameter is null."))
        );

        var max = (int)Math.Round(
            (double)(parameters[1] ?? throw new NullReferenceException("Second parameter is null."))
        );

        return min >= max ? min : Randomization.Next(min, max + 1);
    }
}