# Five-Key Exchange Simulator

A Windows Forms (.NET 8) desktop demo for Visual Studio.

## Open and run
1. Install Visual Studio 2022 with the **.NET desktop development** workload.
2. Open `FiveKeySimulator.csproj` in Visual Studio.
3. Select the `FiveKeySimulator` startup project and press **F5**.

## What it demonstrates
- Two simulated computers exchange five pairs of visible public numbers.
- For each pair, both sides calculate the same toy shared secret:
  `shared = (A_public × B_public) mod 101`
- The five different shared values are added and reduced:
  `final_key = (secret1 + secret2 + secret3 + secret4 + secret5) mod 101`
- The messaging window unlocks only after all five exchanges succeed.
- Messages are transformed with a Caesar-style letter shift using `final_key mod 26`.
- Plaintext, ciphertext and decrypted plaintext are shown separately.
- Use **Force next exchange to fail** to test the failure display.

## Important security warning
This is deliberately NOT cryptography. Both public values reveal everything needed to calculate each shared value, and the Caesar shift is trivial to break. The app is an educational UI/protocol simulator only. Do not use it to protect real messages.

The app retries random number generation if a shared secret duplicates one of the earlier four, so the five displayed shared values are distinct for each successful run.
