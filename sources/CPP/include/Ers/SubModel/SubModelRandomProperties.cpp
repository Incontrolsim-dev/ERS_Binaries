#include "SubModelRandomProperties.h"

#include "Ers/Api.h"

namespace Ers
{
    void SubModelRandomProperties::SetRandomGenerator(Ers::RandomGeneratorType randomNumberGeneratorType)
    {
        Ers::Engine::ERS_SubModelRandomProperties_SetRandomGenerator_Type(CorePtr(), static_cast<int>(randomNumberGeneratorType));
    }

    void SubModelRandomProperties::SetRepetitive(bool value)
    {
        Ers::Engine::ERS_SubModelRandomProperties_SetRepetitive(CorePtr(), value);
    }

    void SubModelRandomProperties::SetAntithetical(bool value)
    {
        Ers::Engine::ERS_SubModelRandomProperties_SetAntithetical(CorePtr(), value);
    }

    void SubModelRandomProperties::SetSeed(size_t seed)
    {
        Ers::Engine::ERS_SubModelRandomProperties_SetSeed(CorePtr(), seed);
    }

    bool SubModelRandomProperties::IsRepetitive()
    {
        return Ers::Engine::ERS_SubModelRandomProperties_IsRepetitive(CorePtr());
    }

    bool SubModelRandomProperties::IsAntithetical()
    {
        return Ers::Engine::ERS_SubModelRandomProperties_IsAntithetical(CorePtr());
    }

    size_t SubModelRandomProperties::GetOriginalSeed() const
    {
        return Ers::Engine::ERS_SubModelRandomProperties_GetOriginalSeed(CorePtr());
    }

    Ers::RandomGenerator& SubModelRandomProperties::GetRandomNumberGenerator()
    {
        void* coreRandomGeneratorInstance = Ers::Engine::ERS_SubModelRandomProperties_GetRandomNumberGenerator(CorePtr());
        return *static_cast<Ers::RandomGenerator*>(coreRandomGeneratorInstance);
    }

    double SubModelRandomProperties::Sample()
    {
        return Ers::Engine::ERS_SubModelRandomProperties_RandomNumberGenerator_Sample(CorePtr());
    }

    // Distribution functions

    double SubModelRandomProperties::Bernoulli(double p, double trueResult, double falseResult)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_Bernoulli(CorePtr(), p, trueResult, falseResult);
    }

    double SubModelRandomProperties::Beta(double alpha, double beta)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_Beta(CorePtr(), alpha, beta);
    }

    double SubModelRandomProperties::BetaFromMean(double mu, double alpha, double beta)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_BetaFromMean(CorePtr(), mu, alpha, beta);
    }

    int SubModelRandomProperties::Binomial(double n, double p)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_Binomial(CorePtr(), n, p);
    }

    double SubModelRandomProperties::Erlang(int k, double lambda)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_Erlang(CorePtr(), k, lambda);
    }

    double SubModelRandomProperties::ErlangFromMean(double mu, int k)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_ErlangFromMean(CorePtr(), mu, k);
    }

    double SubModelRandomProperties::Gamma(double alpha, double theta)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_Gamma(CorePtr(), alpha, theta);
    }

    double SubModelRandomProperties::GammaFromMean(double mu, double alpha)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_GammaFromMean(CorePtr(), mu, alpha);
    }

    int SubModelRandomProperties::Geometric(double p)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_Geometric(CorePtr(), p);
    }

    int SubModelRandomProperties::GeometricFromMean(double mu)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_GeometricFromMean(CorePtr(), mu);
    }

    double SubModelRandomProperties::Logistic(double mu, double s)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_Logistic(CorePtr(), mu, s);
    }

    double SubModelRandomProperties::LogisticFromStdDev(double mu, double sigma)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_LogisticFromStdDev(CorePtr(), mu, sigma);
    }

    double SubModelRandomProperties::LogLogistic(double alpha, double beta)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_LogLogistic(CorePtr(), alpha, beta);
    }

    double SubModelRandomProperties::LogLogisticFromMean(double mu, double beta)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_LogLogisticFromMean(CorePtr(), mu, beta);
    }

    double SubModelRandomProperties::LogNormal(double mu, double sigma)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_LogNormal(CorePtr(), mu, sigma);
    }

    double SubModelRandomProperties::LogNormalFromMean(double mu, double sigma)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_LogNormalFromMean(CorePtr(), mu, sigma);
    }

    int SubModelRandomProperties::NegBinomial(double r, double p)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_NegBinomial(CorePtr(), r, p);
    }

    double SubModelRandomProperties::NegExp(double beta)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_NegExp(CorePtr(), beta);
    }

    double SubModelRandomProperties::Normal(double mu, double sigma)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_Normal(CorePtr(), mu, sigma);
    }

    double SubModelRandomProperties::PearsonT5(double alpha, double beta)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_PearsonT5(CorePtr(), alpha, beta);
    }

    double SubModelRandomProperties::PearsonT5FromMean(double mu, double alpha)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_PearsonT5FromMean(CorePtr(), mu, alpha);
    }

    double SubModelRandomProperties::PearsonT6(double alpha, double beta)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_PearsonT6(CorePtr(), alpha, beta);
    }

    double SubModelRandomProperties::PearsonT6FromMean(double mu, double alpha, double beta)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_PearsonT6FromMean(CorePtr(), mu, alpha, beta);
    }

    int SubModelRandomProperties::Poisson(double lambda)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_Poisson(CorePtr(), lambda);
    }

    double SubModelRandomProperties::RandomDouble(double b)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_RandomDouble(CorePtr(), b);
    }

    int SubModelRandomProperties::RandomInt(int b)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_RandomInt(CorePtr(), b);
    }

    double SubModelRandomProperties::StudentT(double nu)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_StudentT(CorePtr(), nu);
    }

    double SubModelRandomProperties::Triangular(double a, double b, double c)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_Triangular(CorePtr(), a, b, c);
    }

    double SubModelRandomProperties::TriangularFromMean(double mu, double a, double b)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_TriangularFromMean(CorePtr(), mu, a, b);
    }

    double SubModelRandomProperties::Weibull(double lambda, double k)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_Weibull(CorePtr(), lambda, k);
    }

    double SubModelRandomProperties::WeibullFromMean(double mu, double k)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_WeibullFromMean(CorePtr(), mu, k);
    }

    double SubModelRandomProperties::Uniform(double a, double b)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_Uniform(CorePtr(), a, b);
    }

    int SubModelRandomProperties::UniformInteger(int a, int b)
    {
        return Ers::Engine::ERS_SubModelRandomProperties_DistributionFunctions_UniformInteger(CorePtr(), a, b);
    }

    void* SubModelRandomProperties::CorePtr()
    {
        return this;
    }

    const void* const SubModelRandomProperties::CorePtr() const
    {
        return this;
    }
} // namespace Ers
