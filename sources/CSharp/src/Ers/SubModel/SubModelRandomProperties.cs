using Ers.Engine;
using System.Runtime.InteropServices;

namespace Ers
{
    /// <summary>
    /// The properties of the <see cref="RandomGenerator"/> attached to a <see cref="SubModel"/>.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public ref struct SubModelRandomProperties
    {
        /// <summary>
        /// Native pointer to the core instance.
        /// </summary>
        public readonly IntPtr CorePtr;

        internal SubModelRandomProperties(IntPtr corePtr) { CorePtr = corePtr; }

        /// <summary>
        /// Set the random number generator by its type.
        /// </summary>
        /// <param name="randomNumberGeneratorType">The type of the new random number generator. See <see
        /// cref="RandomGeneratorType"/>.</param>
        public void SetRandomGenerator(RandomGeneratorType randomNumberGeneratorType)
        {
            ErsEngine.ERS_SubModelRandomProperties_SetRandomGenerator_Type(CorePtr, (int)randomNumberGeneratorType);
        }

        /// <summary>
        /// Get the random number generator attached to the <see cref="SubModel"/>.
        /// </summary>
        /// <returns></returns>
        public RandomGenerator GetRandomNumberGenerator()
        {
            IntPtr coreRandomGeneratorInstance = ErsEngine.ERS_SubModelRandomProperties_GetRandomNumberGenerator(CorePtr);

            unsafe
            {
                return new RandomGenerator(coreRandomGeneratorInstance);
            }
        }

        // Distribution functions

        /// <summary>
        /// Bernoulli distribution with configurable result values.
        /// </summary>
        /// <param name="p">Success probability p in [0, 1].</param>
        /// <param name="trueResult">Value returned on success.</param>
        /// <param name="falseResult">Value returned on failure.</param>
        /// <returns>trueResult on success; falseResult on failure.</returns>
        public double Bernoulli(double p, double trueResult = 1, double falseResult = 0) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_Bernoulli(CorePtr, p, trueResult, falseResult);

        /// <summary>
        /// Beta distribution.
        /// </summary>
        /// <param name="alpha">Alpha (α), shape (&gt; 0).</param>
        /// <param name="beta">Beta (β), shape (&gt; 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public double Beta(double alpha, double beta) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_Beta(CorePtr, alpha, beta);

        /// <summary>
        /// Scaled beta distribution with support [0, mu * (alpha + beta) / alpha].
        /// </summary>
        /// <param name="mu">Mu (μ), mean of the generated distribution (&gt; 0).</param>
        /// <param name="alpha">Alpha (α), shape (&gt; 0).</param>
        /// <param name="beta">Beta (β), shape (&gt; 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public double BetaFromMean(double mu, double alpha, double beta) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_BetaFromMean(CorePtr, mu, alpha, beta);

        /// <summary>
        /// Binomial distribution.
        /// </summary>
        /// <param name="n">Number of trials n, rounded to a nonnegative integer.</param>
        /// <param name="p">Success probability p in [0, 1].</param>
        /// <returns>A sample from the distribution.</returns>
        public int Binomial(double n, double p) => ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_Binomial(CorePtr, n, p);

        /// <summary>
        /// Erlang distribution.
        /// </summary>
        /// <param name="k">Shape k, the positive integer number of exponential stages.</param>
        /// <param name="lambda">Lambda (λ), rate (&gt; 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public double Erlang(int k, double lambda) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_Erlang(CorePtr, k, lambda);

        /// <summary>
        /// Erlang distribution with a given mean.
        /// </summary>
        /// <param name="mu">Mu (μ), mean of the generated distribution (&gt; 0).</param>
        /// <param name="k">Shape k, the positive integer number of exponential stages.</param>
        /// <returns>A sample from the distribution.</returns>
        public double ErlangFromMean(double mu, int k) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_ErlangFromMean(CorePtr, mu, k);

        /// <summary>
        /// Gamma distribution in the shape-scale parameterization.
        /// </summary>
        /// <param name="alpha">Alpha (α), shape (&gt; 0).</param>
        /// <param name="theta">Theta (θ), scale (&gt; 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public double Gamma(double alpha, double theta) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_Gamma(CorePtr, alpha, theta);

        /// <summary>
        /// Gamma distribution with a given mean and scale theta = mu / alpha.
        /// </summary>
        /// <param name="mu">Mu (μ), mean of the generated distribution (&gt; 0).</param>
        /// <param name="alpha">Alpha (α), shape (&gt; 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public double GammaFromMean(double mu, double alpha) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_GammaFromMean(CorePtr, mu, alpha);

        /// <summary>
        /// Geometric distribution counting failures before the first success.
        /// </summary>
        /// <param name="p">Success probability p in (0, 1].</param>
        /// <returns>A sample from the distribution.</returns>
        public int Geometric(double p) => ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_Geometric(CorePtr, p);

        /// <summary>
        /// Geometric distribution counting failures before the first success, with a given mean.
        /// </summary>
        /// <param name="mu">Mu (μ), expected number of failures (&gt;= 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public int GeometricFromMean(double mu) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_GeometricFromMean(CorePtr, mu);

        /// <summary>
        /// Logistic distribution.
        /// </summary>
        /// <param name="mu">Mu (μ), location and mean.</param>
        /// <param name="s">Scale s (&gt; 0); standard deviation is s * pi / sqrt(3).</param>
        /// <returns>A sample from the distribution.</returns>
        public double Logistic(double mu, double s) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_Logistic(CorePtr, mu, s);

        /// <summary>
        /// Logistic distribution with a given mean and standard deviation.
        /// </summary>
        /// <param name="mu">Mu (μ), location and mean.</param>
        /// <param name="sigma">Sigma (σ), standard deviation of the generated distribution (&gt; 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public double LogisticFromStdDev(double mu, double sigma) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_LogisticFromStdDev(CorePtr, mu, sigma);

        /// <summary>
        /// Log-logistic distribution.
        /// </summary>
        /// <param name="alpha">Alpha (α), scale (&gt; 0).</param>
        /// <param name="beta">Beta (β), shape (&gt; 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public double LogLogistic(double alpha, double beta) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_LogLogistic(CorePtr, alpha, beta);

        /// <summary>
        /// Log-logistic distribution with a given mean.
        /// </summary>
        /// <param name="mu">Mu (μ), mean of the generated distribution (&gt; 0).</param>
        /// <param name="beta">Beta (β), shape (&gt; 1, so the mean exists).</param>
        /// <returns>A sample from the distribution.</returns>
        public double LogLogisticFromMean(double mu, double beta) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_LogLogisticFromMean(CorePtr, mu, beta);

        /// <summary>
        /// Log-normal distribution: ln(X) is normal with mean mu and standard deviation sigma.
        /// </summary>
        /// <param name="mu">Mu (μ), mean of ln(X).</param>
        /// <param name="sigma">Sigma (σ), standard deviation of ln(X) (&gt; 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public double LogNormal(double mu, double sigma) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_LogNormal(CorePtr, mu, sigma);
        /// <summary>
        /// Log-normal distribution specified by the arithmetic mean and standard deviation of X.
        /// </summary>
        /// <param name="mu">Mu (μ), arithmetic mean of X (&gt; 0).</param>
        /// <param name="sigma">Sigma (σ), standard deviation of X (&gt; 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public double LogNormalFromMean(double mu, double sigma) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_LogNormalFromMean(CorePtr, mu, sigma);

        /// <summary>
        /// Negative binomial distribution counting failures before r successes.
        /// </summary>
        /// <param name="r">Target number of successes r, rounded to a positive integer.</param>
        /// <param name="p">Success probability p in (0, 1].</param>
        /// <returns>A sample from the distribution.</returns>
        public int NegBinomial(double r, double p) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_NegBinomial(CorePtr, r, p);

        /// <summary>
        /// Negative exponential distribution in the scale parameterization.
        /// </summary>
        /// <param name="beta">Beta (β), scale and mean (&gt; 0), equal to 1 / lambda for rate lambda.</param>
        /// <returns>A sample from the distribution.</returns>
        public double NegExp(double beta) => ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_NegExp(CorePtr, beta);

        /// <summary>
        /// Normal distribution.
        /// </summary>
        /// <param name="mu">Mu (μ), mean.</param>
        /// <param name="sigma">Sigma (σ), standard deviation of the generated distribution (&gt; 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public double Normal(double mu, double sigma) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_Normal(CorePtr, mu, sigma);

        /// <summary>
        /// Pearson type V (inverse-gamma) distribution.
        /// </summary>
        /// <param name="alpha">Alpha (α), shape (&gt; 0).</param>
        /// <param name="beta">Beta (β), scale (&gt; 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public double PearsonT5(double alpha, double beta) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_PearsonT5(CorePtr, alpha, beta);

        /// <summary>
        /// Pearson type V (inverse-gamma) distribution with scale beta = mu * (alpha - 1).
        /// </summary>
        /// <param name="mu">Mu (μ), mean of the generated distribution (&gt; 0).</param>
        /// <param name="alpha">Alpha (α), shape (&gt; 1, so the mean exists).</param>
        /// <returns>A sample from the distribution.</returns>
        public double PearsonT5FromMean(double mu, double alpha) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_PearsonT5FromMean(CorePtr, mu, alpha);

        /// <summary>
        /// Pearson type VI (beta prime) distribution.
        /// </summary>
        /// <param name="alpha">Alpha (α), shape (&gt; 0).</param>
        /// <param name="beta">Beta (β), shape (&gt; 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public double PearsonT6(double alpha, double beta) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_PearsonT6(CorePtr, alpha, beta);

        /// <summary>
        /// Scaled Pearson type VI (beta prime) distribution with a given mean.
        /// </summary>
        /// <param name="mu">Mu (μ), mean of the generated distribution (&gt; 0).</param>
        /// <param name="alpha">Alpha (α), shape (&gt; 0).</param>
        /// <param name="beta">Beta (β), shape (&gt; 1, so the mean exists).</param>
        /// <returns>A sample from the distribution.</returns>
        public double PearsonT6FromMean(double mu, double alpha, double beta) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_PearsonT6FromMean(CorePtr, mu, alpha, beta);

        /// <summary>
        /// Poisson distribution.
        /// </summary>
        /// <param name="lambda">Lambda (λ), expected count and rate per unit interval (&gt;= 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public int Poisson(double lambda) => ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_Poisson(CorePtr, lambda);

        /// <summary>
        /// Uniform distribution of doubles between 0 and b.
        /// </summary>
        /// <param name="b">Upper bound b (&gt;= 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public double RandomDouble(double b) => ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_RandomDouble(CorePtr, b);

        /// <summary>
        /// Uniform distribution of integers from 0 through b, inclusive.
        /// </summary>
        /// <param name="b">Upper bound b (&gt;= 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public int RandomInt(int b) => ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_RandomInt(CorePtr, b);

        /// <summary>
        /// Standard Student's t distribution (location 0, scale 1).
        /// Mean is 0 for nu &gt; 1; variance is nu / (nu - 2) for nu &gt; 2.
        /// </summary>
        /// <param name="nu">Nu (ν), positive, finite degrees of freedom; may be noninteger.</param>
        /// <returns>A sample from the distribution.</returns>
        public double StudentT(double nu) => ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_StudentT(CorePtr, nu);

        /// <summary>
        /// Triangular distribution.
        /// </summary>
        /// <param name="a">Lower bound a.</param>
        /// <param name="b">Upper bound b, with a &lt; b.</param>
        /// <param name="c">Mode c, with a &lt;= c &lt;= b.</param>
        /// <returns>A sample from the distribution.</returns>
        public double Triangular(double a, double b, double c) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_Triangular(CorePtr, a, b, c);

        /// <summary>
        /// Triangular distribution with mode c = 3 * mu - a - b.
        /// </summary>
        /// <param name="mu">Mu (μ), mean; the implied mode c must lie in [a, b].</param>
        /// <param name="a">Lower bound a.</param>
        /// <param name="b">Upper bound b, with a &lt; b.</param>
        /// <returns>A sample from the distribution.</returns>
        public double TriangularFromMean(double mu, double a, double b) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_TriangularFromMean(CorePtr, mu, a, b);

        /// <summary>
        /// Weibull distribution.
        /// </summary>
        /// <param name="lambda">Lambda (λ), scale (&gt; 0).</param>
        /// <param name="k">Shape k (&gt; 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public double Weibull(double lambda, double k) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_Weibull(CorePtr, lambda, k);

        /// <summary>
        /// Weibull distribution with a given mean.
        /// </summary>
        /// <param name="mu">Mu (μ), mean of the generated distribution (&gt; 0).</param>
        /// <param name="k">Shape k (&gt; 0).</param>
        /// <returns>A sample from the distribution.</returns>
        public double WeibullFromMean(double mu, double k) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_WeibullFromMean(CorePtr, mu, k);

        /// <summary>
        /// Uniform distribution of doubles on [a, b].
        /// </summary>
        /// <param name="a">Lower bound a.</param>
        /// <param name="b">Upper bound b, with a &lt;= b.</param>
        /// <returns>A sample from the distribution.</returns>
        public double Uniform(double a, double b) => ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_Uniform(CorePtr, a, b);

        /// <summary>
        /// Uniform distribution of integers on [a, b], including both bounds.
        /// </summary>
        /// <param name="a">Lower bound a.</param>
        /// <param name="b">Upper bound b, with a &lt;= b.</param>
        /// <returns>A sample from the distribution.</returns>
        public int UniformInteger(int a, int b) =>
            ErsEngine.ERS_SubModelRandomProperties_DistributionFunctions_UniformInteger(CorePtr, a, b);
    }
}
