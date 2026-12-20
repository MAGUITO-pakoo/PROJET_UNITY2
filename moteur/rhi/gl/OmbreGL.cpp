#include "moteur/rhi/TypesRhi.h"
#include "moteur/rhi/gl/Gl.h"

namespace moteur::rhi::gl {

PoigneeOmbre creerCarteOmbre(int largeur, int hauteur) {
    PoigneeOmbre carte{0, 0, largeur, hauteur};

    glGenFramebuffers(1, &carte.fbo);
    glGenTextures(1, &carte.textureProfondeur);

    glBindTexture(GL_TEXTURE_2D, carte.textureProfondeur);
    glTexImage2D(GL_TEXTURE_2D, 0, GL_DEPTH_COMPONENT24, largeur, hauteur, 0,
                 GL_DEPTH_COMPONENT, GL_FLOAT, nullptr);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MIN_FILTER, GL_NEAREST);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_MAG_FILTER, GL_NEAREST);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_WRAP_S, GL_CLAMP_TO_BORDER);
    glTexParameteri(GL_TEXTURE_2D, GL_TEXTURE_WRAP_T, GL_CLAMP_TO_BORDER);
    const float bordure[4] = {1.0f, 1.0f, 1.0f, 1.0f};
    glTexParameterfv(GL_TEXTURE_2D, GL_TEXTURE_BORDER_COLOR, bordure);

    glBindFramebuffer(GL_FRAMEBUFFER, carte.fbo);
    glFramebufferTexture2D(GL_FRAMEBUFFER, GL_DEPTH_ATTACHMENT, GL_TEXTURE_2D,
                           carte.textureProfondeur, 0);
    glDrawBuffer(GL_NONE);
    glReadBuffer(GL_NONE);
    glBindFramebuffer(GL_FRAMEBUFFER, 0);
    return carte;
}

void commencerPasseOmbre(const PoigneeOmbre &carte) {
    glViewport(0, 0, carte.largeur, carte.hauteur);
    glBindFramebuffer(GL_FRAMEBUFFER, carte.fbo);
    glClear(GL_DEPTH_BUFFER_BIT);
    glCullFace(GL_FRONT); // Réduit l'acné d'ombre sur la passe profondeur
}

void terminerPasseOmbre(int largeurEcran, int hauteurEcran, const PoigneeOmbre &carte, int uniteTexture) {
    glCullFace(GL_BACK);
    glBindFramebuffer(GL_FRAMEBUFFER, 0);
    glViewport(0, 0, largeurEcran, hauteurEcran);
    glActiveTexture(GL_TEXTURE0 + uniteTexture);
    glBindTexture(GL_TEXTURE_2D, carte.textureProfondeur);
}

void detruireCarteOmbre(PoigneeOmbre &carte) {
    if (carte.textureProfondeur != 0) {
        glDeleteTextures(1, &carte.textureProfondeur);
        carte.textureProfondeur = 0;
    }
    if (carte.fbo != 0) {
        glDeleteFramebuffers(1, &carte.fbo);
        carte.fbo = 0;
    }
}

} // namespace moteur::rhi::gl