import { Injectable } from '@angular/core';

const RSA_MODULUS_LENGTH = 2048;
const RSA_PUBLIC_EXPONENT = new Uint8Array([0x01, 0x00, 0x01]);
const HASH = 'SHA-256';

const STORAGE_PREFIX = 'e2e_keys_';

export interface KeyPairExport {
  publicKey: string;
  privateKey: string;
}

function arrayBufferToBase64(buffer: ArrayBuffer): string {
  const bytes = new Uint8Array(buffer);
  let binary = '';
  for (let i = 0; i < bytes.byteLength; i++) {
    binary += String.fromCharCode(bytes[i]);
  }
  return btoa(binary);
}

@Injectable({ providedIn: 'root' })
export class KeyPairService {
  private readonly crypto = typeof globalThis !== 'undefined' && globalThis.crypto?.subtle;

  async generateEncryptionKeyPair(): Promise<KeyPairExport> {
    if (!this.crypto) {
      throw new Error('Web Crypto API недоступна');
    }
    const pair = await this.crypto.generateKey(
      {
        name: 'RSA-OAEP',
        modulusLength: RSA_MODULUS_LENGTH,
        publicExponent: RSA_PUBLIC_EXPONENT,
        hash: HASH,
      },
      true,
      ['encrypt', 'decrypt'],
    );
    const [publicKey, privateKey] = await Promise.all([
      this.crypto.exportKey('spki', pair.publicKey),
      this.crypto.exportKey('pkcs8', pair.privateKey),
    ]);
    return {
      publicKey: arrayBufferToBase64(publicKey),
      privateKey: arrayBufferToBase64(privateKey),
    };
  }

  async generateSigningKeyPair(): Promise<KeyPairExport> {
    if (!this.crypto) {
      throw new Error('Web Crypto API недоступна');
    }
    const pair = await this.crypto.generateKey(
      {
        name: 'RSA-PSS',
        modulusLength: RSA_MODULUS_LENGTH,
        publicExponent: RSA_PUBLIC_EXPONENT,
        hash: HASH,
      },
      true,
      ['sign', 'verify'],
    );
    const [publicKey, privateKey] = await Promise.all([
      this.crypto.exportKey('spki', pair.publicKey),
      this.crypto.exportKey('pkcs8', pair.privateKey),
    ]);
    return {
      publicKey: arrayBufferToBase64(publicKey),
      privateKey: arrayBufferToBase64(privateKey),
    };
  }

  async generateRegistrationKeyPairs(): Promise<{
    publicKeyEncryption: string;
    publicKeySigning: string;
    privateKeyEncryption: string;
    privateKeySigning: string;
  }> {
    const [enc, sig] = await Promise.all([
      this.generateEncryptionKeyPair(),
      this.generateSigningKeyPair(),
    ]);
    return {
      publicKeyEncryption: enc.publicKey,
      publicKeySigning: sig.publicKey,
      privateKeyEncryption: enc.privateKey,
      privateKeySigning: sig.privateKey,
    };
  }

  storePrivateKeys(
    username: string,
    privateKeyEncryption: string,
    privateKeySigning: string,
  ): void {
    if (typeof localStorage === 'undefined') return;
    const key = `${STORAGE_PREFIX}${username}`;
    localStorage.setItem(
      key,
      JSON.stringify({
        encryption: privateKeyEncryption,
        signing: privateKeySigning,
      }),
    );
  }

  getStoredPrivateKeys(username: string): {
    encryption: string;
    signing: string;
  } | null {
    if (typeof localStorage === 'undefined') return null;
    const raw = localStorage.getItem(`${STORAGE_PREFIX}${username}`);
    if (!raw) return null;
    try {
      return JSON.parse(raw) as { encryption: string; signing: string };
    } catch {
      return null;
    }
  }
}
