#pragma once

#include <cstddef>
#include <memory>
#include <string>
#include <unordered_map>

#include "Ers/Math/RandomGenerator.h"
#include "Ers/Math/RandomGeneratorType.h"

namespace Ers
{
    class SubModelRandomProperties
    {
      public:
        SubModelRandomProperties()                                           = delete;
        SubModelRandomProperties(const SubModelRandomProperties&)            = delete;
        SubModelRandomProperties(SubModelRandomProperties&&)                 = delete;
        SubModelRandomProperties& operator=(SubModelRandomProperties&&)      = delete;
        SubModelRandomProperties& operator=(const SubModelRandomProperties&) = delete;
        ~SubModelRandomProperties()                                          = delete;

        void SetRandomGenerator(Ers::RandomGeneratorType randomNumberGeneratorType);
        void SetRepetitive(bool value);
        void SetAntithetical(bool value);
        void SetSeed(size_t seed);
        bool IsRepetitive();
        bool IsAntithetical();

        [[nodiscard]] size_t GetOriginalSeed() const;

        [[nodiscard]] Ers::RandomGenerator& GetRandomNumberGenerator();
        double Sample();

        // Distribution functions

        /// @brief Bernoulli distribution with configurable result values.
        /// @param p Success probability p in [0, 1].
        /// @param trueResult Value returned on success.
        /// @param falseResult Value returned on failure.
        /// @return trueResult on success; falseResult on failure.
        double Bernoulli(double p, double trueResult, double falseResult);

        /// @brief Beta distribution.
        /// @param alpha Alpha (α), shape (> 0).
        /// @param beta Beta (β), shape (> 0).
        /// @return A sample from the distribution.
        double Beta(double alpha, double beta);
        /// @brief Scaled beta distribution with support [0, mu * (alpha + beta) / alpha].
        /// @param mu Mu (μ), mean of the generated distribution (> 0).
        /// @param alpha Alpha (α), shape (> 0).
        /// @param beta Beta (β), shape (> 0).
        /// @return A sample from the distribution.
        double BetaFromMean(double mu, double alpha, double beta);

        /// @brief Binomial distribution.
        /// @param n Number of trials n, rounded to a nonnegative integer.
        /// @param p Success probability p in [0, 1].
        /// @return A sample from the distribution.
        int Binomial(double n, double p);

        /// @brief Erlang distribution.
        /// @param k Shape k, the positive integer number of exponential stages.
        /// @param lambda Lambda (λ), rate (> 0).
        /// @return A sample from the distribution.
        double Erlang(int k, double lambda);
        /// @brief Erlang distribution with a given mean.
        /// @param mu Mu (μ), mean of the generated distribution (> 0).
        /// @param k Shape k, the positive integer number of exponential stages.
        /// @return A sample from the distribution.
        double ErlangFromMean(double mu, int k);

        /// @brief Gamma distribution in the shape-scale parameterization.
        /// @param alpha Alpha (α), shape (> 0).
        /// @param theta Theta (θ), scale (> 0).
        /// @return A sample from the distribution.
        double Gamma(double alpha, double theta);
        /// @brief Gamma distribution with a given mean and scale theta = mu / alpha.
        /// @param mu Mu (μ), mean of the generated distribution (> 0).
        /// @param alpha Alpha (α), shape (> 0).
        /// @return A sample from the distribution.
        double GammaFromMean(double mu, double alpha);

        /// @brief Geometric distribution counting failures before the first success.
        /// @param p Success probability p in (0, 1].
        /// @return A sample from the distribution.
        int Geometric(double p);
        /// @brief Geometric distribution counting failures before the first success, with a given mean.
        /// @param mu Mu (μ), expected number of failures (>= 0).
        /// @return A sample from the distribution.
        int GeometricFromMean(double mu);

        /// @brief Logistic distribution.
        /// @param mu Mu (μ), location and mean.
        /// @param s Scale s (> 0); standard deviation is s * pi / sqrt(3).
        /// @return A sample from the distribution.
        double Logistic(double mu, double s);
        /// @brief Logistic distribution with a given mean and standard deviation.
        /// @param mu Mu (μ), location and mean.
        /// @param sigma Sigma (σ), standard deviation of the generated distribution (> 0).
        /// @return A sample from the distribution.
        double LogisticFromStdDev(double mu, double sigma);

        /// @brief Log-logistic distribution.
        /// @param alpha Alpha (α), scale (> 0).
        /// @param beta Beta (β), shape (> 0).
        /// @return A sample from the distribution.
        double LogLogistic(double alpha, double beta);
        /// @brief Log-logistic distribution with a given mean.
        /// @param mu Mu (μ), mean of the generated distribution (> 0).
        /// @param beta Beta (β), shape (> 1, so the mean exists).
        /// @return A sample from the distribution.
        double LogLogisticFromMean(double mu, double beta);

        /// @brief Log-normal distribution: ln(X) is normal with mean mu and standard deviation sigma.
        /// @param mu Mu (μ), mean of ln(X).
        /// @param sigma Sigma (σ), standard deviation of ln(X) (> 0).
        /// @return A sample from the distribution.
        double LogNormal(double mu, double sigma);
        /// @brief Log-normal distribution specified by the arithmetic mean and standard deviation of X.
        /// @param mu Mu (μ), arithmetic mean of X (> 0).
        /// @param sigma Sigma (σ), standard deviation of X (> 0).
        /// @return A sample from the distribution.
        double LogNormalFromMean(double mu, double sigma);

        /// @brief Negative binomial distribution counting failures before r successes.
        /// @param r Target number of successes r, rounded to a positive integer.
        /// @param p Success probability p in (0, 1].
        /// @return A sample from the distribution.
        int NegBinomial(double r, double p);

        /// @brief Negative exponential distribution in the scale parameterization.
        /// @param beta Beta (β), scale and mean (> 0), equal to 1 / lambda for rate lambda.
        /// @return A sample from the distribution.
        double NegExp(double beta);

        /// @brief Normal distribution.
        /// @param mu Mu (μ), mean.
        /// @param sigma Sigma (σ), standard deviation of the generated distribution (> 0).
        /// @return A sample from the distribution.
        double Normal(double mu, double sigma);

        /// @brief Pearson type V (inverse-gamma) distribution.
        /// @param alpha Alpha (α), shape (> 0).
        /// @param beta Beta (β), scale (> 0).
        /// @return A sample from the distribution.
        double PearsonT5(double alpha, double beta);
        /// @brief Pearson type V (inverse-gamma) distribution with scale beta = mu * (alpha - 1).
        /// @param mu Mu (μ), mean of the generated distribution (> 0).
        /// @param alpha Alpha (α), shape (> 1, so the mean exists).
        /// @return A sample from the distribution.
        double PearsonT5FromMean(double mu, double alpha);

        /// @brief Pearson type VI (beta prime) distribution.
        /// @param alpha Alpha (α), shape (> 0).
        /// @param beta Beta (β), shape (> 0).
        /// @return A sample from the distribution.
        double PearsonT6(double alpha, double beta);
        /// @brief Scaled Pearson type VI (beta prime) distribution with a given mean.
        /// @param mu Mu (μ), mean of the generated distribution (> 0).
        /// @param alpha Alpha (α), shape (> 0).
        /// @param beta Beta (β), shape (> 1, so the mean exists).
        /// @return A sample from the distribution.
        double PearsonT6FromMean(double mu, double alpha, double beta);

        /// @brief Poisson distribution.
        /// @param lambda Lambda (λ), expected count and rate per unit interval (>= 0).
        /// @return A sample from the distribution.
        int Poisson(double lambda);

        /// @brief Uniform distribution of doubles between 0 and b.
        /// @param b Upper bound b (>= 0).
        /// @return A sample from the distribution.
        double RandomDouble(double b);
        /// @brief Uniform distribution of integers from 0 through b, inclusive.
        /// @param b Upper bound b (>= 0).
        /// @return A sample from the distribution.
        int RandomInt(int b);

        /// @brief Standard Student's t distribution (location 0, scale 1).
        /// Mean is 0 for nu > 1; variance is nu / (nu - 2) for nu > 2.
        /// @param nu Nu (ν), positive, finite degrees of freedom; may be noninteger.
        /// @return A sample from the distribution.
        double StudentT(double nu);

        /// @brief Triangular distribution.
        /// @param a Lower bound a.
        /// @param b Upper bound b, with a < b.
        /// @param c Mode c, with a <= c <= b.
        /// @return A sample from the distribution.
        double Triangular(double a, double b, double c);
        /// @brief Triangular distribution with mode c = 3 * mu - a - b.
        /// @param mu Mu (μ), mean; the implied mode c must lie in [a, b].
        /// @param a Lower bound a.
        /// @param b Upper bound b, with a < b.
        /// @return A sample from the distribution.
        double TriangularFromMean(double mu, double a, double b);

        /// @brief Weibull distribution.
        /// @param lambda Lambda (λ), scale (> 0).
        /// @param k Shape k (> 0).
        /// @return A sample from the distribution.
        double Weibull(double lambda, double k);
        /// @brief Weibull distribution with a given mean.
        /// @param mu Mu (μ), mean of the generated distribution (> 0).
        /// @param k Shape k (> 0).
        /// @return A sample from the distribution.
        double WeibullFromMean(double mu, double k);

        /// @brief Uniform distribution of doubles on [a, b].
        /// @param a Lower bound a.
        /// @param b Upper bound b, with a <= b.
        /// @return A sample from the distribution.
        double Uniform(double a, double b);
        /// @brief Uniform distribution of integers on [a, b], including both bounds.
        /// @param a Lower bound a.
        /// @param b Upper bound b, with a <= b.
        /// @return A sample from the distribution.
        int UniformInteger(int a, int b);

        void* CorePtr();
        const void* const CorePtr() const;
    };
} // namespace Ers
