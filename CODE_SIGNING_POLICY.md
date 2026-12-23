# Code signing policy

TI-Lage Monitor is published as an open source project from this public repository:

- Repository: https://github.com/JImmyB0nes/TILageMonitor
- Releases: https://github.com/JImmyB0nes/TILageMonitor/releases
- License: MIT

## Signature

Free code signing provided by [SignPath.io](https://about.signpath.io/), certificate by [SignPath Foundation](https://signpath.org/).

Only Windows installers built from the source code of this repository with the versioned release workflow are signed. Every published version is checked by the release process before signing and then approved for signing manually.

## Roles

- Committer and maintainer: Randy Carter (JImmyB0nes)
- Reviewer: changes by third parties are reviewed through GitHub pull requests.
- Approver: Randy Carter (JImmyB0nes) approves published installers for signing.

Multi-factor authentication is intended for the GitHub account and SignPath.

## Privacy

TI-Lage Monitor does not transfer personal data to other systems unless the user explicitly requests it. The application only retrieves the public API data needed to display the TI status. Local settings and history stay on the device.

## Uninstall

The Windows installer includes a regular uninstaller, available in the Windows settings or the list of installed apps.
