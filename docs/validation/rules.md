# Rules

A rule judges one value and either passes it or returns a message. This page is the catalog of
what ships; [Writing your own rules](/validation/custom-rules) covers what does not.

<Figure src="/snapshots/fig-validation-rules-light.png" dark="/snapshots/fig-validation-rules-dark.png" alt="Eight fields, each failing a different built-in rule and showing its default message" caption="Each built-in rule failing, with the wording it uses when you give it none. The label above each field is the rule's short form." />

## The built-ins

| Rule | Short form | Passes when | Default message |
| --- | --- | --- | --- |
| `RequiredRule` | `required` | Text is not blank, something is selected, the box is checked, a list is not empty. | *{0} is required.* — or *{0} must be checked.* for a check box |
| `MinLengthRule` | `min:8` | Text has at least that many characters, or a list that many items. | *{0} must be at least 8 characters.* |
| `MaxLengthRule` | `max:40` | Text has at most that many characters, or a list that many items. | *{0} must be at most 40 characters.* |
| `PatternRule` | `pattern:\d{5}` | Text matches the expression in full. | *{0} is not in the expected format.* |
| `EmailRule` | `email` | Text is shaped like an address: something, `@`, a domain with a dot. | *Enter a complete email address.* |
| `UrlRule` | `url` | Text is an absolute `http` or `https` address. | *Enter a full web address, starting with https://.* |
| `RangeRule` | `range:16,130` | A number lies within the bounds, inclusive. | *{0} must be between 16 and 130.* |
| `MatchesRule` | `matches:Password` | The value equals the value of the control with that `Name`. | *{0} does not match Password.* |
| `RequiredIfRule` | `requiredif:Type,Business` | The field is filled in, or another field does not call for it. | *{0} is required.* |
| `CompareRule` | `after:Start`, `gte:Min` | The value stands in the stated relation to another field. | *{0} must be after Start.* |
| `CustomRule` | — | A function you supply returns true. | *{0} is not valid.* |
| `CustomAsyncRule` | — | An asynchronous function you supply completes with true. | *{0} is not available.* |

`{0}` is the field's name. [Where the name comes from](/validation/messages#how-a-field-is-named).

For a list, "length" is the number of items. `min:1` on a `PickList` means "choose at least one",
and `max:3` on a `FileUpload` means "at most three files".

## Empty values pass

Every rule except `RequiredRule` **passes an empty value**. A ZIP code field with only a pattern on
it may be left blank; add `required` when it may not.

That keeps "must be filled in" one decision in one place instead of a side effect of every other
rule. It also means you can stack rules in the order that reads best without worrying that
`email` will complain about an empty field *and* `required` will too.

```xml
<!-- Optional, but if given, it must be a website. -->
<kit:TextField Label="Website" kit:Validation.Rule="url" />

<!-- Required, and must be a website. -->
<kit:TextField Label="Website" kit:Validation.Rule="required|url" />
```

What counts as empty is the same everywhere — `ValidationRule.IsEmpty(value)` is public so your own
rules can agree with it:

| Value | Empty? |
| --- | --- |
| `null` | yes |
| Text that is blank or whitespace | yes |
| `false` (an unchecked box) | yes |
| `double.NaN` | yes |
| A collection with no items | yes |
| `0`, `"0"` | no |

## Order and the first failure

Rules run in the order they are written, and **the first to fail supplies the message**. Put
`required` first, so an empty field says "Email is required" rather than "Enter a complete email
address".

Asynchronous rules always run last, and only if every other rule passed — there is no point asking a
server whether a username is free when it is also three characters too short.

## The short form

`kit:Validation.Rule` takes rules separated by `|`, with arguments after a colon:

```xml
<kit:TextField kit:Validation.Rule="required|email" />
<kit:TextField kit:Validation.Rule="required|min:3|max:20" />
<kit:NumericField kit:Validation.Rule="range:16,130" />
<kit:NumericField kit:Validation.Rule="range:16," />       <!-- at least 16, no upper bound -->
<kit:TextField kit:Validation.Rule="pattern:\d{5}" />
<kit:TextField IsPassword="True" kit:Validation.Rule="matches:Password" />
```

Some rules have a second name, for people arriving from elsewhere:

| Name | Also accepted |
| --- | --- |
| `min` | `minlength` |
| `max` | `maxlength` |
| `pattern` | `regex` |
| `matches` | `confirmed` |
| `range` | `between` |
| `requiredif` | `required_if` |
| `gt` | `after` |
| `gte` | |
| `lt` | `before` |
| `lte` | |

An unknown name throws a `FormatException` naming the rule and the whole string — at load time, not
the first time someone presses Submit.

A pattern containing `|` cannot be written in the short form, because `|` separates rules. Use a
`PatternRule` element for it.

Setting `Validation.Rule` **replaces** the field's rules with the ones it names. If you add rules in
code with `AddRules`, do not also set `Rule` on the same control afterwards.

## The element form

Use elements when a rule has a message of your own, or a property you want to bind:

```xml
<kit:TextField Label="Email">
    <kit:Validation.Rules>
        <kit:RequiredRule Message="{Binding Strings.EmailRequired}" />
        <kit:EmailRule Message="That is not an email address." />
        <kit:MaxLengthRule Length="{Binding Limits.Email}" />
    </kit:Validation.Rules>
</kit:TextField>
```

Rules are `AvaloniaObject`s, so `Message`, `Length`, `Minimum`, `Maximum`, `Pattern` and `Other` are
all bindable. That is how a translated message or a limit that comes from the view model reaches a
rule.

## One-line reference

| If you need to say… | Write |
| --- | --- |
| Must be filled in | `required` |
| At least 8 characters | `min:8` |
| No more than 280 characters | `max:280` |
| Between 3 and 20 characters | `min:3\|max:20` |
| A five-digit ZIP code | `pattern:\d{5}` |
| An email address | `email` |
| A website | `url` |
| 16 to 130 | `range:16,130` |
| Same as the Password field | `matches:Password` |
| Required only for business accounts | `requiredif:AccountType,Business` |
| End after the start | `after:Start` |
| Choose at least one | `min:1` (on a list) or `required` |
| Must be ticked | `required` (on a check box or switch) |

## See also

- [Messages and styling](/validation/messages) — what each failure looks like.
- [Supported controls](/validation/controls) — which value each control is judged on.
- [Rule classes](/validation/api/rules) — every rule's properties and members.
