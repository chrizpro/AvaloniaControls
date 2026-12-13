# Validation

Part of [Extensions](/extensions/). Currently included in `AvaloniaControls.Kit`; separate NuGet packaging is planned.


Rules you attach to any form control, a choice of when they run, and a `Form` that checks them all
before it submits. It is deliberately small — no schema language, no plugin system — but it covers
what most forms need: required fields, lengths, formats, ranges, a password and its confirmation, a
check that has to ask a server, and a summary of what is wrong.

```xml
<kit:Form Command="{Binding CreateAccountCommand}">
    <StackPanel Spacing="14">
        <kit:ValidationSummary />
        <kit:TextField Label="Email" kit:Validation.Rule="required|email" />
        <kit:TextField IsPassword="True" x:Name="Password" Label="Password" kit:Validation.Rule="required|min:12" />
        <kit:TextField IsPassword="True" Label="Confirm password" kit:Validation.Rule="required|matches:Password" />
        <kit:CheckBox x:Name="Terms" Content="I agree to the terms" kit:Validation.Rule="required" />
        <kit:ValidationMessage For="{Binding #Terms}" />
        <kit:Button Content="Create account" Command="{Binding $parent[kit:Form].SubmitCommand}" />
    </StackPanel>
</kit:Form>
```

<Example
  example="validation-form"
  poster="/snapshots/fig-validation-form-light.png"
  posterDark="/snapshots/fig-validation-form-dark.png"
  :height="760"
  caption="The form after pressing Create account half-filled. Try ada as a username: the check waits on a pretend server." />

Nothing here replaces Avalonia's own validation. Errors from a view model that implements
`INotifyDataErrorInfo`, or from a binding that throws, still reach the control the usual way. This is
for the rules that belong to the *form* rather than the model: that a field was left empty, that a
confirmation does not match, that an email is not shaped like one.

## The ideas

<div class="kit-api-path" role="list" aria-label="The five parts of validation">
  <div class="kit-api-path__item" role="listitem"><strong>Rules</strong><span>judge one value</span></div>
  <div class="kit-api-path__item" role="listitem"><strong>Modes</strong><span>decide when</span></div>
  <div class="kit-api-path__item" role="listitem"><strong>Messages</strong><span>go where errors already show</span></div>
  <div class="kit-api-path__item" role="listitem"><strong>Forms</strong><span>gather fields</span></div>
  <div class="kit-api-path__item" role="listitem"><strong>Summary</strong><span>lists what is wrong</span></div>
</div>

<p class="kit-principle">A rule says whether a value is acceptable. A mode says when to ask. The
control says where to put the answer. None of the three knows about the others.</p>

Because those three are separate, each can be changed without touching the others: swap `Eager` for
`Lazy` on a whole form with one attribute, give one rule a translated message, or put a rule on a
control the library has never heard of by naming the property to read.

## Where to go next

<SectionCards :items="[
  { tag: 'Start', title: 'Getting started', text: 'One validated field, then a form, in four small steps.', link: '/validation/getting-started' },
  { tag: 'Concept', title: 'Rules', text: 'Every built-in rule, its short form, its wording, and a picture of it failing.', link: '/validation/rules' },
  { tag: 'Concept', title: 'Interaction modes', text: 'Eager, Aggressive, Lazy and Passive — when a field speaks up, and why Eager is the default.', link: '/validation/modes' },
  { tag: 'Concept', title: 'Messages and styling', text: 'Where a message appears, how fields are named, and how to style an invalid control.', link: '/validation/messages' },
  { tag: 'Concept', title: 'Forms', text: 'Submit, reset, focus the first problem, and list what is wrong.', link: '/validation/forms' },
  { tag: 'Guide', title: 'Supported controls', text: 'Which value each control is judged on, and how to point a rule at any other.', link: '/validation/controls' },
  { tag: 'Guide', title: 'Fields that depend on each other', text: 'A password and its confirmation, and a date that has to follow another.', link: '/validation/cross-field' },
  { tag: 'Guide', title: 'Asynchronous and server rules', text: 'Debounced checks that ask a server, and a server error that beats the rules.', link: '/validation/async' },
  { tag: 'Guide', title: 'Writing your own rules', text: 'A one-off function, or a rule class you can reuse and bind.', link: '/validation/custom-rules' },
  { tag: 'Guide', title: 'Testing validation', text: 'Rules are plain objects. Test them without a window.', link: '/validation/testing' },
  { tag: 'Example', title: 'A sign-up form', text: 'The whole thing, in full, as compiled XAML with the view model behind it.', link: '/validation/sign-up-form' },
  { tag: 'Example', title: 'Settings with unsaved changes', text: 'Use dirty tracking to warn before leaving a form that has been edited.', link: '/validation/unsaved-changes' },
  { tag: 'Reference', title: 'API reference', text: 'Every attached property, rule class, form member and supporting type.', link: '/validation/api/' },
]" />

## What it does not do

It does not validate an object model in one place. There is no schema you write once and apply to a
form; rules live on controls. When the rules belong to the model, implement `INotifyDataErrorInfo`
on it and let Avalonia's binding validation carry them — [A validated settings form](/recipes/settings-form)
shows that route, and [Messages and styling](/validation/messages#with-inotifydataerrorinfo) shows how
the two combine.
