#pragma once

#include "NKContainers/String/NkString.h"
#include "moteur/rhi/TypesRhi.h"

namespace moteur::rhi {

class NuanceurRhi {
public:
    NuanceurRhi() = default;
    ~NuanceurRhi();

    NuanceurRhi(const NuanceurRhi &) = delete;
    NuanceurRhi &operator=(const NuanceurRhi &) = delete;

    bool compiler(const nkentseu::NkString &sommets, const nkentseu::NkString &fragments);
    void detruire();
    void activer() const;

    void definirMat4(const char *nom, const float *valeurs16) const;
    void definirVec3(const char *nom, float x, float y, float z) const;
    void definirInt(const char *nom, int valeur) const;

    bool estValide() const { return mProgramme.valide(); }
    const nkentseu::NkString &erreur() const { return mErreur; }

private:
    PoigneeProgramme mProgramme;
    nkentseu::NkString mErreur;
};

} // namespace moteur::rhi