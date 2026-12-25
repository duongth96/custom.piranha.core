Vue.component("form-input-block", {
    props: ["uid", "toolbar", "model", "meta"],
    data: () => ({
        inputTypes: ["text", "email", "date", "tel", "number", "radio", "checkbox", "textarea", "select"],
        valueType: "text",
        valueLabel: "",
        valueOption: '{"required": true}'
    }),
    methods: {
        chooseTab: function (e) {
            this.activeTab = e.meta.id;
        },
        valueReady: (_ctx) => {
            if (_ctx.model.body.value) {
                _ctx.valueType = _ctx.model.body.value.type;
                _ctx.valueLabel = _ctx.model.body.value.label;
                _ctx.valueOption = _ctx.model.body.value.option;
            } else
                _ctx.model.body.value = {type:_ctx.valueType, label:_ctx.valueLabel, option: _ctx.valueOption};
        },
        setTitle: (_ctx) => {
            _ctx.$emit('update-title', {
                uid: _ctx.uid,
                title: `${_ctx.valueLabel} (${_ctx.valueType})`
            });
        }
    },
    watch: {
        valueType(val) {
            this.model.body.value.type = val;
            this.setTitle(this);
        },
        valueLabel(val) {
            this.model.body.value.label = val;
            this.setTitle(this);
        },
        valueOption(val) {
            this.model.body.value.option = val;
        }
    },
    mounted: function () {
        console.log(this.model);
        this.valueReady(this);
        this.setTitle(this);
    },
    template:`
    <div>
        <div class="form-group col-sm-12">
            <input :name="uid+'type'" list="input-types" class="form-control" placeholder="Input type" v-model="valueType">
            <datalist id="input-types">
              <option v-for="t in inputTypes" :value="t"></option>
            </datalist>
        </div>
        <div class="form-group col-sm-12">
            <input :name="uid+'label'" class="form-control" placeholder="Label" v-model="valueLabel">
        </div>
        <div class="form-group col-sm-12">
            <textarea :name="uid+'option'" class="form-control" v-model="valueOption"></textarea>
        </div>
    </div>`
});
