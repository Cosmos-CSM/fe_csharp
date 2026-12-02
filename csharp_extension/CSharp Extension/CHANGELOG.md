# CSM Foundation Core CHANGELOG

## [x.x.x] - xx.xx-xxxx

### Added

- New [ReflectionError] class to handle reflection errors in a more structured way. 
- New [Constants] strucs was added for common hardcoded strings.

### Changed

Some features have been changed or improved.

- [SystemUtils] static class is now a injection dependency class. 
- [GetGlobalVar] in [SystemUtils] class now returns both the target and variable value in a tuple.

## [1.2.5] - 02.10-2025

### **Patched**

Fixes for bugs or problems detected.

- An error was found with unsynced namespaces when the package got renamed.
